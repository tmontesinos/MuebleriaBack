using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Entidades;
using Data.Repositorio;
using Entities.Entidades;
using log4net;

namespace Business.Managers
{
    public class TiposFacturasManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(TiposFacturasManager));
        private readonly TiposFacturaRepositorio repositorio;
        
        public TiposFacturasManager()
        {
            repositorio = new TiposFacturaRepositorio();
        }
        
        public List<TiposFacturas> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los tipos de factura");
                var tiposFactura = repositorio.ObtenerTodos();
                log4.Info($"Tipos de factura obtenidos: {tiposFactura.Count}");
                return tiposFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los tipos de factura: {ex.Message}", ex);
                return new List<TiposFacturas>();
            }
        }
        
        public TiposFacturas Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo tipo de factura con ID: {id}");
                var tipoFactura = repositorio.Obtener(id);
                if (tipoFactura != null)
                {
                    log4.Info($"Tipo de factura encontrado: {tipoFactura.nombre}");
                }
                else
                {
                    log4.Warn($"Tipo de factura con ID {id} no encontrado");
                }
                return tipoFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener tipo de factura {id}: {ex.Message}", ex);
                return null;
            }
        }
        
        public TiposFacturas ObtenerPorPrefijo(string prefijo)
        {
            try
            {
                log4.Info($"Obteniendo tipo de factura por prefijo: {prefijo}");
                var tipoFactura = repositorio.ObtenerPorPrefijo(prefijo);
                if (tipoFactura != null)
                {
                    log4.Info($"Tipo de factura encontrado por prefijo: {tipoFactura.nombre}");
                }
                else
                {
                    log4.Warn($"Tipo de factura con prefijo {prefijo} no encontrado");
                }
                return tipoFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener tipo de factura por prefijo {prefijo}: {ex.Message}", ex);
                return null;
            }
        }

        public TiposFacturas ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo tipo de factura por nombre: {nombre}");
                var tipoFactura = repositorio.ObtenerPorNombre(nombre);
                if (tipoFactura != null)
                {
                    log4.Info($"Tipo de factura encontrado por nombre: {tipoFactura.nombre}");
                }
                else
                {
                    log4.Warn($"Tipo de factura con nombre {nombre} no encontrado");
                }
                return tipoFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener tipo de factura por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(TiposFacturas datos)
        {
            try
            {
                log4.Info($"Insertando nuevo tipo de factura: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del tipo de factura no puede estar vacío");
                    return false;
                }

                // Validar que el prefijo no esté vacío
                if (string.IsNullOrWhiteSpace(datos.prefijo))
                {
                    log4.Warn("El prefijo del tipo de factura no puede estar vacío");
                    return false;
                }

                // Validar que el nombre no exista
                var tipoFacturaExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (tipoFacturaExistente != null)
                {
                    log4.Warn($"Tipo de factura con nombre {datos.nombre} ya existe");
                    return false;
                }

                // Validar que el prefijo no exista
                var tipoFacturaConPrefijo = repositorio.ObtenerPorPrefijo(datos.prefijo);
                if (tipoFacturaConPrefijo != null)
                {
                    log4.Warn($"Tipo de factura con prefijo {datos.prefijo} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Tipo de factura insertado exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar tipo de factura: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(TiposFacturas datos)
        {
            try
            {
                log4.Info($"Editando tipo de factura: {datos.Id}");
                
                var tipoFacturaExistente = repositorio.Obtener(datos.Id);
                if (tipoFacturaExistente == null)
                {
                    log4.Error($"Tipo de factura no encontrado: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del tipo de factura no puede estar vacío");
                    return false;
                }

                // Validar que el prefijo no esté vacío
                if (string.IsNullOrWhiteSpace(datos.prefijo))
                {
                    log4.Warn("El prefijo del tipo de factura no puede estar vacío");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otro tipo de factura
                var tipoFacturaConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (tipoFacturaConNombre != null && tipoFacturaConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otro tipo de factura");
                    return false;
                }

                // Verificar que el prefijo no esté en uso por otro tipo de factura
                var tipoFacturaConPrefijo = repositorio.ObtenerPorPrefijo(datos.prefijo);
                if (tipoFacturaConPrefijo != null && tipoFacturaConPrefijo.Id != datos.Id)
                {
                    log4.Warn($"Prefijo {datos.prefijo} ya existe en otro tipo de factura");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Tipo de factura actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar tipo de factura: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado del tipo de factura {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del tipo de factura {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del tipo de factura {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del tipo de factura {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del tipo de factura {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del tipo de factura {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
