using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Repositorio;
using Entities.Entidades;
using log4net;

namespace Business.Managers
{
    public class ClientesManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(ClientesManager));
        private readonly ClientesRepositorio repositorio;
        
        public ClientesManager()
        {
            repositorio = new ClientesRepositorio();
        }
        
        public List<Clientes> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los clientes");
                var clientes = repositorio.ObtenerTodos();
                log4.Info($"Clientes obtenidos: {clientes.Count}");
                return clientes;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los clientes: {ex.Message}", ex);
                return new List<Clientes>();
            }
        }

        public Clientes Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo cliente con ID: {id}");
                var cliente = repositorio.Obtener(id);
                if (cliente != null)
                {
                    log4.Info($"Cliente encontrado: {cliente.apellidoYnombre}");
                }
                else
                {
                    log4.Warn($"Cliente con ID {id} no encontrado");
                }
                return cliente;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener cliente {id}: {ex.Message}", ex);
                return null;
            }
        }

        public Clientes ObtenerPorDni(int numeroDocumento)
        {
            try
            {
                log4.Info($"Obteniendo cliente por DNI: {numeroDocumento}");
                var cliente = repositorio.ObtenerPorDni(numeroDocumento);
                if (cliente != null)
                {
                    log4.Info($"Cliente encontrado por DNI: {cliente.apellidoYnombre}");
                }
                else
                {
                    log4.Warn($"Cliente con DNI {numeroDocumento} no encontrado");
                }
                return cliente;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener cliente por DNI {numeroDocumento}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(Clientes datos)
        {
            try
            {
                log4.Info($"Insertando nuevo cliente: {datos.apellidoYnombre}");
                
                // Validar que el DNI no exista
                if (datos.numeroDocumento != null)
                {
                    var clienteExistente = repositorio.ObtenerPorDni(Convert.ToInt32(datos.numeroDocumento));
                    if (clienteExistente != null)
                    {
                        log4.Warn($"Cliente con DNI {datos.numeroDocumento} ya existe");
                        return false;
                    }
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Cliente insertado exitosamente: {datos.apellidoYnombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar cliente: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(Clientes datos)
        {
            try
            {
                log4.Info($"Editando cliente: {datos.Id}");
                
                var clienteExistente = repositorio.Obtener(datos.Id);
                if (clienteExistente == null)
                {
                    log4.Error($"Cliente no encontrado: {datos.Id}");
                    return false;
                }

                // Verificar que el DNI no esté en uso por otro cliente
                if (datos.numeroDocumento != null)
                {
                    var clienteConDni = repositorio.ObtenerPorDni(Convert.ToInt32(datos.numeroDocumento));
                    if (clienteConDni != null && clienteConDni.Id != datos.Id)
                    {
                        log4.Warn($"DNI {datos.numeroDocumento} ya existe en otro cliente");
                        return false;
                    }
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Cliente actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar cliente: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int idCliente, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del cliente {idCliente} a IsDeleted: {isdelete}");
                
                var cliente = repositorio.Obtener(idCliente);
                if (cliente == null)
                {
                    log4.Error($"Cliente no encontrado: {idCliente}");
                    return false;
                }

                cliente.IsDeleted = isdelete;
                cliente.userLog = userLog;
                cliente.fechaLog = fechaLog;

                var resultado = repositorio.Editar(cliente);
                
                if (resultado)
                {
                    log4.Info($"Estado del cliente {idCliente} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del cliente {idCliente}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
