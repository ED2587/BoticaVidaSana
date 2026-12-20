using BoticaVidaSana_CSharp.Models;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Data;

public static class CatalogoInicial
{
    // Se respetan los precios, cantidades y fichas de los códigos existentes.
    public static async Task<int> Completar(AppDbContext db)
    {
        var categorias = (await db.Categorias.ToListAsync()).ToDictionary(x=>x.Nombre,StringComparer.OrdinalIgnoreCase);
        var proveedores = (await db.Proveedores.ToListAsync()).ToDictionary(x=>x.Ruc);
        var codigos = (await db.Productos.Select(x=>x.Codigo).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int nuevos = 0;
        void Agregar(string codigo,string nombre,decimal precio,int unidades,DateTime vence,string categoria,string ruc)
        {
            if (!codigos.Add(codigo)) return;
            if(!categorias.ContainsKey(categoria)) categorias[categoria]=new CategoriaProducto{Nombre=categoria};
            db.Productos.Add(new Producto{Codigo=codigo,Nombre=nombre,Precio=precio,Stock=unidades,
                FechaVencimiento=vence,Categoria=categorias[categoria],Proveedor=proveedores[ruc]});
            nuevos++;
        }
        proveedores.TryAdd("20601234567",new Proveedor{Ruc="20601234567",RazonSocial="Distribuidora Salud Perú SAC",Correo="ventas@saludperu.com",Telefono="987654321"});
        proveedores.TryAdd("20555666771",new Proveedor{Ruc="20555666771",RazonSocial="FarmaAndina Distribuciones",Correo="contacto@farmaandina.pe",Telefono="965112233"});
        proveedores.TryAdd("20444555662",new Proveedor{Ruc="20444555662",RazonSocial="Laboratorios Vida Farma",Correo="pedidos@vidafarma.pe",Telefono="944778899"});
        proveedores.TryAdd("20333444553",new Proveedor{Ruc="20333444553",RazonSocial="Medisur Importaciones",Correo="ventas@medisur.pe",Telefono="933224455"});
        Agregar("MED001","Paracetamol 500 mg",4.50m,80,Reloj.Ahora.Date.AddYears(2),"Analgésicos","20601234567");
        Agregar("MED002","Ibuprofeno 400 mg",6.90m,45,Reloj.Ahora.Date.AddMonths(18),"Analgésicos","20601234567");
        Agregar("MED003","Naproxeno 550 mg",8.80m,9,Reloj.Ahora.Date.AddMonths(10),"Analgésicos","20555666771");
        Agregar("MED004","Diclofenaco gel 1%",12.90m,18,Reloj.Ahora.Date.AddMonths(14),"Analgésicos","20444555662");
        Agregar("ATB001","Amoxicilina 500 mg",15.90m,24,Reloj.Ahora.Date.AddMonths(11),"Antibióticos","20444555662");
        Agregar("ATB002","Azitromicina 500 mg",22.50m,12,Reloj.Ahora.Date.AddMonths(9),"Antibióticos","20555666771");
        Agregar("ATB003","Cefalexina 500 mg",18.40m,7,Reloj.Ahora.Date.AddMonths(7),"Antibióticos","20333444553");
        Agregar("VIT001","Vitamina C 1000 mg",12.50m,35,Reloj.Ahora.Date.AddYears(2),"Vitaminas","20601234567");
        Agregar("VIT002","Complejo B x 30 tabletas",19.90m,28,Reloj.Ahora.Date.AddMonths(20),"Vitaminas","20555666771");
        Agregar("VIT003","Multivitamínico adulto",32.90m,14,Reloj.Ahora.Date.AddMonths(16),"Vitaminas","20444555662");
        Agregar("VIT004","Vitamina D3 2000 UI",27.50m,5,Reloj.Ahora.Date.AddMonths(12),"Vitaminas","20333444553");
        Agregar("RES001","Loratadina 10 mg",9.50m,40,Reloj.Ahora.Date.AddMonths(15),"Respiratorio","20601234567");
        Agregar("RES002","Jarabe para la tos adulto",18.90m,10,Reloj.Ahora.Date.AddDays(50),"Respiratorio","20555666771");
        Agregar("RES003","Descongestionante nasal en aerosol",16.90m,16,Reloj.Ahora.Date.AddMonths(8),"Respiratorio","20333444553");
        Agregar("RES004","Pastillas para garganta miel limón",7.90m,32,Reloj.Ahora.Date.AddMonths(13),"Respiratorio","20444555662");
        Agregar("DIG001","Omeprazol 20 mg",11.90m,38,Reloj.Ahora.Date.AddMonths(19),"Digestivo","20444555662");
        Agregar("DIG002","Sales de rehidratación oral",3.50m,60,Reloj.Ahora.Date.AddMonths(24),"Digestivo","20601234567");
        Agregar("DIG003","Simeticona gotas",13.90m,8,Reloj.Ahora.Date.AddDays(35),"Digestivo","20555666771");
        Agregar("DIG004","Antiácido masticable",6.50m,4,Reloj.Ahora.Date.AddMonths(6),"Digestivo","20333444553");
        Agregar("DER001","Clotrimazol crema 1%",14.80m,20,Reloj.Ahora.Date.AddMonths(17),"Dermatología","20333444553");
        Agregar("DER002","Bloqueador solar FPS 50",39.90m,25,Reloj.Ahora.Date.AddMonths(22),"Dermatología","20555666771");
        Agregar("DER003","Alcohol medicinal 70%",8.50m,55,Reloj.Ahora.Date.AddMonths(30),"Dermatología","20601234567");
        Agregar("DER004","Agua oxigenada 120 ml",5.80m,6,Reloj.Ahora.Date.AddDays(28),"Dermatología","20444555662");
        Agregar("HIG001","Gel antibacterial 250 ml",9.90m,50,Reloj.Ahora.Date.AddYears(2),"Higiene","20601234567");
        Agregar("HIG002","Jabón antiséptico",7.50m,30,Reloj.Ahora.Date.AddMonths(18),"Higiene","20555666771");
        Agregar("HIG003","Mascarillas quirúrgicas x 50",18.00m,22,Reloj.Ahora.Date.AddYears(3),"Higiene","20333444553");
        Agregar("HIG004","Papel higiénico húmedo",10.90m,3,Reloj.Ahora.Date.AddMonths(14),"Higiene","20444555662");
        Agregar("BOT001","Gasas estériles x 10",6.20m,44,Reloj.Ahora.Date.AddMonths(25),"Botiquín","20601234567");
        Agregar("BOT002","Vendas elásticas 4 pulgadas",8.70m,11,Reloj.Ahora.Date.AddYears(3),"Botiquín","20555666771");
        Agregar("BOT003","Curitas surtidas x 100",12.40m,2,Reloj.Ahora.Date.AddMonths(21),"Botiquín","20333444553");
        Agregar("BOT004","Termómetro digital",24.90m,17,Reloj.Ahora.Date.AddYears(4),"Botiquín","20444555662");
        Agregar("INF001","Pañal infantil talla M",36.90m,15,Reloj.Ahora.Date.AddYears(2),"Infantil","20555666771");
        Agregar("INF002","Jarabe pediátrico multivitamínico",21.90m,6,Reloj.Ahora.Date.AddDays(45),"Infantil","20444555662");
        Agregar("INF003","Crema para escaldaduras",17.60m,19,Reloj.Ahora.Date.AddMonths(16),"Infantil","20333444553");
        Agregar("INF004","Toallitas húmedas para bebé",11.80m,26,Reloj.Ahora.Date.AddMonths(18),"Infantil","20601234567");
        await db.SaveChangesAsync();
        return nuevos;
    }
}
