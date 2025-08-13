using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Entities.Entidades;

namespace Data
{
    public class ApplicationContext : DbContext
    {
        /*
        Enable-migrations
        Add-migration –configuration Data.Migrations.Configuration "inicial"
        Update-database –configuration Data.Migrations.Configuration
        -IgnoreChanges para no modificar la base
        */
        // OBJETOS
        //
        // public DbSet<Entidad> Entidad { get; set; }
        //
        //
        //PRIMARIAS
        
        //OTRAS
        public DbSet<MediosPagos> MediosPagos { get; set; }
        public DbSet<UnidadMedida> UnidadMedida { get; set; }
        public DbSet<AlicuotaIva> AlicuotaIva { get; set; }
        //USUARO
        public DbSet<Clientes> Clientes { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Perfiles> Perfiles { get; set; }

        //PRUCTOS CATEGORIA MVIMIENTOS DE STOCK
        public DbSet<Productos> Productos { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<StockMovimientos> StockMovimientos { get; set; }
        
        //FACURA
        public DbSet<Facturas> Factura { get; set; }
        public DbSet<FacturaTributo> FacturaTributo { get; set; }
        public DbSet<FacturaDetalle> FacturaDetalle { get; set; }
        public DbSet<TiposFacturas> TiposFactura { get; set; }
        public DbSet<EstadosFactura> EstadosFactura { get; set; }

        //VENTAS
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<VentaDetalle> VentaDetalle { get; set; }
        public DbSet<Sucursales> Sucursales { get; set; }
        public DbSet<EventosLog> EventosLog { get; set; }

        public ApplicationContext()
                : base("name=MyConection")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");
            //Para que no pluralize los nombres.
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
