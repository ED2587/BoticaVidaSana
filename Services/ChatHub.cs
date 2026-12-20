using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Services;

public class ChatHub : Hub
{
    public const string RolesPersonal = "ADMINISTRADOR,FARMACEUTICO,CAJERO";
    static readonly string[] RolesPermitidos = RolesPersonal.Split(',');

    readonly AppDbContext db;
    public ChatHub(AppDbContext db)=>this.db=db;
    string? RolPersonal => RolesPermitidos.FirstOrDefault(rol => Context.User?.IsInRole(rol) == true);
    bool Personal => RolPersonal != null;
    string Sala(string? solicitada)
    {
        if(!string.IsNullOrEmpty(solicitada)){
            if(!Personal || !Guid.TryParseExact(solicitada,"N",out _))throw new HubException("Acceso restringido.");
            return solicitada;
        }
        return Context.GetHttpContext()!.Session.GetString("sala")??throw new HubException("Recarga el portal.");
    }
    public async Task<object> Salas()
    {
        if(!Personal)throw new HubException("Acceso restringido.");
        await Groups.AddToGroupAsync(Context.ConnectionId,"equipo");
        var ids=db.Mensajes.GroupBy(x=>x.Sala).Select(g=>g.Max(x=>x.Id));
        return await db.Mensajes.Where(x=>ids.Contains(x.Id)).OrderByDescending(x=>x.Id)
          .Select(x=>new{x.Sala,Estado=x.Tipo=="Cierre"?"Finalizada":x.Tipo=="Consulta"||(x.Tipo==null&&x.Autor=="Visitante")?"Pendiente":"Atendida"}).ToListAsync();
    }
    public async Task<List<Mensaje>> Abrir(string? sala)
    {
        var id=Sala(sala);
        if(Context.Items.TryGetValue("actual",out var anteriorId) && anteriorId is string anterior && anterior!=id)
            await Groups.RemoveFromGroupAsync(Context.ConnectionId,anterior);
        Context.Items["actual"]=id;
        await Groups.AddToGroupAsync(Context.ConnectionId,id);
        var lista=await db.Mensajes.Where(x=>x.Sala==id).OrderByDescending(x=>x.Id).Take(60).ToListAsync();
        lista.Reverse();
        return lista;
    }
    public Task Escribiendo(string? sala)=>Clients.OthersInGroup(Sala(sala)).SendAsync("Escribe",Sala(sala));

    public Task Enviar(string? sala,string texto)=>Guardar(sala,texto,string.IsNullOrEmpty(sala)?"Consulta":"Respuesta");
    public Task Finalizar(string sala)
    {
        if(!Personal||string.IsNullOrEmpty(sala))throw new HubException("Acceso restringido.");
        return Guardar(sala,"Atención finalizada. Puedes iniciar una nueva consulta.","Cierre");
    }
    public async Task Compartir(string sala,int productoId)
    {
        if(!Personal||string.IsNullOrEmpty(sala))throw new HubException("Acceso restringido.");
        var hoy=Reloj.Ahora.Date;
        var p=await db.Productos.SingleOrDefaultAsync(x=>x.Id==productoId&&x.Activo&&x.Stock>0&&x.FechaVencimiento>=hoy)
            ?? throw new HubException("Producto no disponible.");
        await Guardar(sala,$"{p.Nombre} · S/ {p.Precio:F2} sin IGV · {p.Stock} disponibles al enviar","Producto",p.Id);
    }
    async Task Guardar(string? sala,string texto,string tipo,int? producto=null)
    {
        if(string.IsNullOrWhiteSpace(texto)||texto.Length>400)throw new HubException("Revisa tu mensaje.");
        var id=Sala(sala);
        if(tipo!="Consulta"){
            var ultimo=await db.Mensajes.Where(x=>x.Sala==id).OrderByDescending(x=>x.Id).FirstOrDefaultAsync();
            if(ultimo==null||ultimo.Tipo=="Cierre")throw new HubException("La atención está cerrada.");
        }
        var m = new Mensaje
        {
            Sala = id,
            Texto = texto.Trim(),
            Tipo = tipo,
            ProductoId = producto,
            Autor = tipo == "Consulta" ? "Visitante" : Context.User!.Identity!.Name!,
            RolAutor = tipo == "Consulta" ? null : RolPersonal
        };
        db.Mensajes.Add(m);
        await db.SaveChangesAsync();
        await Clients.Group(id).SendAsync("Mensaje",m);
        await Clients.Group("equipo").SendAsync("Aviso",id,tipo);
    }
}
