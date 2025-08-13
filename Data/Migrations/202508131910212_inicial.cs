namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class inicial : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Perfil", newName: "AlicuotaIva");
            RenameTable(name: "dbo.StockMovimiento", newName: "StockMovimientos");
            RenameTable(name: "dbo.TipoComprobante", newName: "Categoria");
            RenameTable(name: "dbo.TiposMovimientos", newName: "Perfiles");
            CreateTable(
                "dbo.EventosLog",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        idUsuario = c.Int(nullable: false),
                        accion = c.String(),
                        modulo = c.String(),
                        descripcion = c.String(),
                        datosAnteriores = c.String(),
                        datosNuevos = c.String(),
                        ipAddress = c.String(),
                        userAgent = c.String(),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.Facturas",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        idEstado = c.Int(nullable: false),
                        idTipoComprobante = c.Int(nullable: false),
                        idCliente = c.Int(nullable: false),
                        fecha = c.DateTime(nullable: false),
                        total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CAE = c.String(),
                        PDF = c.String(),
                        CAECancelacion = c.String(),
                        FechaCancelacionAFIP = c.DateTime(),
                        TuFacturaAppId = c.String(),
                        FechaSincronizacionTuFacturaApp = c.DateTime(),
                        EstadoTuFacturaApp = c.String(),
                        MotivoCancelacion = c.String(),
                        SincronizadoTuFacturaApp = c.Boolean(nullable: false),
                        ErrorTuFacturaApp = c.String(),
                        IntentosSincronizacion = c.Int(),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.Sucursales",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        nombre = c.String(),
                        direccion = c.String(),
                        telefono = c.String(),
                        email = c.String(),
                        tipoProducto = c.String(),
                        activa = c.Boolean(nullable: false),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.TiposFacturas",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        nombre = c.String(),
                        prefijo = c.String(),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.VentaDetalle",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        idVenta = c.Int(nullable: false),
                        idProducto = c.Int(nullable: false),
                        cantidad = c.Int(nullable: false),
                        precioUnitario = c.Decimal(nullable: false, precision: 18, scale: 2),
                        subtotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        descuento = c.Decimal(nullable: false, precision: 18, scale: 2),
                        total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.Ventas",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        idCliente = c.Int(nullable: false),
                        idUsuario = c.Int(nullable: false),
                        idMedioPago = c.Int(nullable: false),
                        fechaVenta = c.DateTime(nullable: false),
                        totalVenta = c.Decimal(nullable: false, precision: 18, scale: 2),
                        estadoVenta = c.String(),
                        sucursal = c.String(),
                        observaciones = c.String(),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            AddColumn("dbo.EstadosFactura", "prefijo", c => c.String());
            AddColumn("dbo.AlicuotaIva", "porcentaje", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.AlicuotaIva", "descripcion", c => c.String());
            AddColumn("dbo.AlicuotaIva", "activo", c => c.Boolean(nullable: false));
            AddColumn("dbo.Productos", "idCategoria", c => c.Int(nullable: false));
            AddColumn("dbo.Productos", "stockMinimo", c => c.Int(nullable: false));
            AddColumn("dbo.StockMovimientos", "motivo", c => c.String());
            AddColumn("dbo.StockMovimientos", "idVenta", c => c.Int());
            AddColumn("dbo.StockMovimientos", "idFactura", c => c.Int());
            AddColumn("dbo.Usuarios", "activo", c => c.Boolean(nullable: false));
            AddColumn("dbo.Usuarios", "sucursal", c => c.String());
            AddColumn("dbo.Usuarios", "ultimoAcceso", c => c.DateTime());
            AlterColumn("dbo.Perfiles", "nombre", c => c.String());
            AlterColumn("dbo.Usuarios", "nombre", c => c.String());
            AlterColumn("dbo.Usuarios", "clave", c => c.String());
            AlterColumn("dbo.Usuarios", "correo", c => c.String());
            DropTable("dbo.Factura");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Factura",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        idEstado = c.Int(nullable: false),
                        idTipoComprobante = c.Int(nullable: false),
                        fecha = c.DateTime(nullable: false),
                        total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CAE = c.String(),
                        PDF = c.String(),
                        isdeleted = c.Boolean(nullable: false),
                        RowVersion = c.Binary(nullable: false, fixedLength: true, timestamp: true, storeType: "rowversion"),
                        fechaCreacion = c.DateTime(),
                        userLog = c.String(),
                        fechaLog = c.DateTime(),
                    })
                .PrimaryKey(t => t.id);
            
            AlterColumn("dbo.Usuarios", "correo", c => c.Int(nullable: false));
            AlterColumn("dbo.Usuarios", "clave", c => c.Int(nullable: false));
            AlterColumn("dbo.Usuarios", "nombre", c => c.Int(nullable: false));
            AlterColumn("dbo.Perfiles", "nombre", c => c.Int(nullable: false));
            DropColumn("dbo.Usuarios", "ultimoAcceso");
            DropColumn("dbo.Usuarios", "sucursal");
            DropColumn("dbo.Usuarios", "activo");
            DropColumn("dbo.StockMovimientos", "idFactura");
            DropColumn("dbo.StockMovimientos", "idVenta");
            DropColumn("dbo.StockMovimientos", "motivo");
            DropColumn("dbo.Productos", "stockMinimo");
            DropColumn("dbo.Productos", "idCategoria");
            DropColumn("dbo.AlicuotaIva", "activo");
            DropColumn("dbo.AlicuotaIva", "descripcion");
            DropColumn("dbo.AlicuotaIva", "porcentaje");
            DropColumn("dbo.EstadosFactura", "prefijo");
            DropTable("dbo.Ventas");
            DropTable("dbo.VentaDetalle");
            DropTable("dbo.TiposFacturas");
            DropTable("dbo.Sucursales");
            DropTable("dbo.Facturas");
            DropTable("dbo.EventosLog");
            RenameTable(name: "dbo.Perfiles", newName: "TiposMovimientos");
            RenameTable(name: "dbo.Categoria", newName: "TipoComprobante");
            RenameTable(name: "dbo.StockMovimientos", newName: "StockMovimiento");
            RenameTable(name: "dbo.AlicuotaIva", newName: "Perfil");
        }
    }
}
