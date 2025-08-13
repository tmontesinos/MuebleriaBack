using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;
using Business.Entidades;
using Data.Repositorio;
using log4net;

namespace Business.Managers
{
    public class UsuariosManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(UsuariosManager));
        private readonly UsuariosRepositorio repositorio;

        public UsuariosManager()
        {
            repositorio = new UsuariosRepositorio();
        }

        public List<Usuarios> ObtenerTodos()
        {
            try
            {
                return repositorio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los usuarios: {ex.Message}", ex);
                return new List<Usuarios>();
            }
        }

        public Usuarios Obtener(int id)
        {
            try
            {
                return repositorio.Obtener(id);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener usuario {id}: {ex.Message}", ex);
                return null;
            }
        }

        public Usuarios Autenticar(LoginDTO datos)
        {
            try
            {
                log4.Info($"Intento de autenticación para usuario: {datos.correo}");
                
                var usuario = repositorio.ObtenerPorCorreo(datos.correo);
                if (usuario == null)
                {
                    log4.Warn($"Usuario no encontrado: {datos.correo}");
                    return null;
                }

                if (!usuario.activo)
                {
                    log4.Warn($"Usuario inactivo: {datos.correo}");
                    return null;
                }

                // Verificar contraseña (en producción usar hash)
                if (usuario.clave != datos.clave)
                {
                    log4.Warn($"Contraseña incorrecta para usuario: {datos.correo}");
                    return null;
                }

                // Actualizar último acceso
                usuario.ultimoAcceso = DateTime.Now;
                usuario.userLog = "Sistema";
                usuario.fechaLog = DateTime.Now;
                repositorio.Actualizar(usuario);

                log4.Info($"Usuario autenticado exitosamente: {datos.correo}");
                return usuario;
            }
            catch (Exception ex)
            {
                log4.Error($"Error en autenticación: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(Usuarios datos)
        {
            try
            {
                log4.Info($"Insertando nuevo usuario: {datos.nombre}");
                
                // Validar que el correo no exista
                var usuarioExistente = repositorio.ObtenerPorCorreo(datos.correo);
                if (usuarioExistente != null)
                {
                    log4.Warn($"Correo ya existe: {datos.correo}");
                    return false;
                }

                datos.activo = true;
                datos.fechaCreacion = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado > 0)
                {
                    log4.Info($"Usuario insertado exitosamente. ID: {resultado}");
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar usuario: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(Usuarios datos)
        {
            try
            {
                log4.Info($"Editando usuario: {datos.Id}");
                
                var usuarioExistente = repositorio.Obtener(datos.Id);
                if (usuarioExistente == null)
                {
                    log4.Error($"Usuario no encontrado: {datos.Id}");
                    return false;
                }

                // Verificar que el correo no esté en uso por otro usuario
                var usuarioConCorreo = repositorio.ObtenerPorCorreo(datos.correo);
                if (usuarioConCorreo != null && usuarioConCorreo.Id != datos.Id)
                {
                    log4.Warn($"Correo ya existe en otro usuario: {datos.correo}");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Actualizar(datos);
                
                if (resultado)
                {
                    log4.Info($"Usuario actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar usuario: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int idUsuario, bool activo, Logs log)
        {
            try
            {
                var usuario = repositorio.Obtener(idUsuario);
                if (usuario == null)
                {
                    log4.Error($"Usuario no encontrado: {idUsuario}");
                    return false;
                }

                usuario.activo = activo;
                usuario.userLog = log?.userLog ?? "Sistema";
                usuario.fechaLog = log?.fechaLog ?? DateTime.Now;

                var resultado = repositorio.Actualizar(usuario);
                
                if (resultado)
                {
                    log4.Info($"Estado de usuario actualizado: {idUsuario} - Activo: {activo}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de usuario: {ex.Message}", ex);
                return false;
            }
        }

        public List<Usuarios> ObtenerPorSucursal(string sucursal)
        {
            try
            {
                return repositorio.ObtenerPorSucursal(sucursal);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener usuarios por sucursal {sucursal}: {ex.Message}", ex);
                return new List<Usuarios>();
            }
        }

        public List<Usuarios> ObtenerPorPerfil(int idPerfil)
        {
            try
            {
                return repositorio.ObtenerPorPerfil(idPerfil);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener usuarios por perfil {idPerfil}: {ex.Message}", ex);
                return new List<Usuarios>();
            }
        }
    }
}
