namespace BoticaVidaSana_CSharp.Models
{
    public class InicioViewModel
    {
        public int TotalProductos { get; set; }
        public int ProductosPorAgotarse { get; set; }
        public int ClientesActivos { get; set; }
        public int ProductosPorVencer { get; set; }
        public List<Producto> ProductosRecientes { get; set; } = new();
    }
}
