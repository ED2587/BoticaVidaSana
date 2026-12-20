using BoticaVidaSana_CSharp.Services;
using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container, siguiendo la estructura vista en clase.
var cultura = new System.Globalization.CultureInfo("es-PE", false);
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultura;
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<NotificarCambios>();
    var m = options.ModelBindingMessageProvider;
    m.SetMissingBindRequiredValueAccessor(_ => "Falta un dato obligatorio.");
    m.SetMissingKeyOrValueAccessor(() => "Falta un dato obligatorio.");
    m.SetMissingRequestBodyRequiredValueAccessor(() => "Faltan los datos de la solicitud.");
    m.SetValueMustNotBeNullAccessor(_ => "Completa este campo.");
    m.SetAttemptedValueIsInvalidAccessor((_,_) => "El valor ingresado no es válido.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "El valor ingresado no es válido.");
    m.SetUnknownValueIsInvalidAccessor(_ => "Revisa el valor ingresado.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Revisa el valor ingresado.");
    m.SetValueIsInvalidAccessor(_ => "El valor ingresado no es válido.");
    m.SetValueMustBeANumberAccessor(_ => "Escribe un número válido.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Escribe un número válido.");
}).ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = _ =>
        new Microsoft.AspNetCore.Mvc.BadRequestObjectResult("Faltan datos o se recibió un valor incorrecto.");
});

builder.Services.AddScoped<VentaRepository>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => o.IdleTimeout = TimeSpan.FromHours(4));
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:5244", "https://localhost:7016").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

ModulosComplementarios.Registrar(builder);
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Events.OnValidatePrincipal = async ctx =>
        {
            var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var actual = ctx.Principal!;
            int.TryParse(actual.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id);
            var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (usuario == null || !usuario.Estado || usuario.Username != actual.Identity!.Name || !actual.IsInRole(usuario.Rol)) ctx.RejectPrincipal();
        };
        options.LoginPath = "/Cuenta/Login";
        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        options.Cookie.Name = "BoticaVidaSana.Sesion";
        options.Cookie.HttpOnly = true;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Crea la base inicial, los datos de demostración y los procedimientos del avance.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (args.Contains("--esquema"))
    {
        Console.WriteLine(context.Database.GenerateCreateScript());
        return;
    }
    await InicializadorDatos.InicializarAsync(context, scope.ServiceProvider);
}

app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePages(async error =>
{
    var r=error.HttpContext.Response;
    r.ContentType="text/plain; charset=utf-8";
    await r.WriteAsync(r.StatusCode switch {
        404=>"No encontramos la página solicitada.",
        403=>"Tu cuenta no tiene permiso para realizar esta acción.",
        401=>"Inicia sesión para continuar.",
        400=>"La solicitud no es válida. Recarga la página y vuelve a intentarlo.",
        413=>"El archivo supera el tamaño permitido.",
        _=>"No se pudo completar la solicitud."
    });
});
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseSession();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<PanelHub>("/panelhub");
ModulosComplementarios.Mapear(app);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Portal}/{action=Index}/{id?}");

app.Run();
