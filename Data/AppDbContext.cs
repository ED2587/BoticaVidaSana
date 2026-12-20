using BoticaVidaSana_CSharp.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<EventoPedido> EventosPedido => Set<EventoPedido>();
        public DbSet<Ficha> Fichas => Set<Ficha>();
        public DbSet<MovimientoStock> Kardex => Set<MovimientoStock>();
        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> Detalles => Set<DetalleVenta>();
        public DbSet<Mensaje> Mensajes => Set<Mensaje>();
        public DbSet<Usuario> Usuarios { get; set; } = default!;
        public DbSet<Producto> Productos { get; set; } = default!;
        public DbSet<CategoriaProducto> Categorias { get; set; } = default!;
        public DbSet<Proveedor> Proveedores { get; set; } = default!;
        public DbSet<Cliente> Clientes { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<EventoPedido>().ToTable("EventosPedido");
            modelBuilder.Entity<MovimientoStock>().ToTable("Kardex");
            modelBuilder.Entity<Ficha>().ToTable("Fichas").HasOne<Producto>().WithOne().HasForeignKey<Ficha>(x=>x.ProductoId);
            modelBuilder.Entity<Venta>().ToTable("Ventas").HasIndex(x => x.Clave).IsUnique();
            modelBuilder.Entity<Mensaje>().ToTable("Mensajes");
            modelBuilder.Entity<DetalleVenta>().ToTable("Detalles").HasOne<Producto>().WithMany().HasForeignKey(x => x.ProductoId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Venta>().HasOne<Cliente>().WithMany().HasForeignKey(x => x.ClienteId);

            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Usuario>().HasIndex(x => x.Username).IsUnique();
            modelBuilder.Entity<Producto>().ToTable("Producto");
            modelBuilder.Entity<Producto>().HasIndex(x => x.Codigo).IsUnique();
            modelBuilder.Entity<Producto>().Property(x => x.Precio).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>().HasOne(x => x.Categoria).WithMany(x => x.Productos)
                .HasForeignKey(x => x.CategoriaProductoId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Producto>().HasOne(x => x.Proveedor).WithMany(x => x.Productos)
                .HasForeignKey(x => x.ProveedorId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<CategoriaProducto>().ToTable("CategoriaProducto");
            modelBuilder.Entity<CategoriaProducto>().HasIndex(x => x.Nombre).IsUnique();
            modelBuilder.Entity<Proveedor>().ToTable("Proveedor");
            modelBuilder.Entity<Proveedor>().HasIndex(x => x.Ruc).IsUnique();
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<Cliente>().HasIndex(x => x.Dni).IsUnique();
        }
    }
}
