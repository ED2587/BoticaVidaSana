namespace BoticaVidaSana_CSharp.Services;

public static partial class ModulosComplementarios
{
    private sealed class Habilitacion { }

    public static bool Habilitados(IServiceProvider servicios) =>
        servicios.GetService(typeof(Habilitacion)) != null;

    public static void Registrar(WebApplicationBuilder builder) => RegistrarServicios(builder);

    public static void Mapear(WebApplication app) => MapearRutas(app);

    static partial void RegistrarServicios(WebApplicationBuilder builder);
    static partial void MapearRutas(WebApplication app);
}
