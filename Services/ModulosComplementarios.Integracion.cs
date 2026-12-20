using BoticaVidaSana_CSharp.Repositories;

namespace BoticaVidaSana_CSharp.Services;

public static partial class ModulosComplementarios
{
    static partial void RegistrarServicios(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton(new Habilitacion());
        builder.Services.AddScoped<ProductoRepository>();
        builder.Services.AddGrpc();
    }

    static partial void MapearRutas(WebApplication app)
    {
        app.MapHub<ChatHub>("/chathub");
        app.MapGrpcService<ProductoGrpc>();
    }
}
