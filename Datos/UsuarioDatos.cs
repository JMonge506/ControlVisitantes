
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Datos
{
    public class UsuarioDatos
    {
        // Objeto encargado de proporcionar la conexión con SQL Server.
        private readonly Conexion conexion = new Conexion();

        // Busca un usuario utilizando su nombre de usuario.
        // Devuelve un objeto Usuario si lo encuentra; de lo contrario, devuelve null.
        public Usuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT IdUsuario, NombreCompleto, NombreUsuario,
                           HashContrasena, Salt, Iteraciones, IdRol,
                           Activo, FechaCreacion, UltimoAcceso
                    FROM dbo.Usuarios
                    WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    // Envía el nombre de usuario mediante un parámetro.
                    comando.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = nombreUsuario;

                    conn.Open();

                    // Ejecuta la consulta y permite leer el resultado.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            // Construye un objeto Usuario con los datos obtenidos.
                            return new Usuario
                            {
                                IdUsuario = lector.GetInt32(0),
                                NombreCompleto = lector.GetString(1),
                                NombreUsuario = lector.GetString(2),
                                HashContrasena = lector.GetFieldValue<byte[]>(3),
                                Salt = lector.GetFieldValue<byte[]>(4),
                                Iteraciones = lector.GetInt32(5),
                                IdRol = lector.GetInt32(6),
                                Activo = lector.GetBoolean(7),
                                FechaCreacion = lector.GetDateTime(8),
                                UltimoAcceso = lector.IsDBNull(9)
                                    ? null
                                    : lector.GetDateTime(9)
                            };
                        }
                    }
                }
            }

            // Devuelve null cuando no se encuentra el usuario.
            return null;
        }

        // Comprueba si un nombre de usuario ya está registrado.
        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT COUNT(1)
                    FROM dbo.Usuarios
                    WHERE NombreUsuario = @NombreUsuario";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = nombreUsuario;

                    conn.Open();

                    // Devuelve true si existe al menos un registro.
                    return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                }
            }
        }

        // Cuenta la cantidad de usuarios registrados en el sistema.
        public int ContarUsuarios()
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = "SELECT COUNT(*) FROM dbo.Usuarios";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    // Obtiene la cantidad total de usuarios.
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        // Obtiene el identificador de un rol mediante su nombre.
        public int ObtenerIdRol(string nombreRol)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT IdRol
                    FROM dbo.Roles
                    WHERE NombreRol = @NombreRol";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@NombreRol", SqlDbType.NVarChar, 50).Value = nombreRol;

                    conn.Open();

                    // Ejecuta la consulta y obtiene el identificador del rol.
                    object? resultado = comando.ExecuteScalar();

                    if (resultado == null || resultado == DBNull.Value)
                    {
                        throw new InvalidOperationException("El rol no existe.");
                    }

                    return Convert.ToInt32(resultado);
                }
            }
        }

        // Registra un nuevo usuario en la base de datos.
        // Devuelve el identificador generado automáticamente por SQL Server.
        public int Registrar(Usuario usuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO dbo.Usuarios
                    (NombreCompleto, NombreUsuario, HashContrasena,
                     Salt, Iteraciones, IdRol)
                    OUTPUT INSERTED.IdUsuario
                    VALUES
                    (@NombreCompleto, @NombreUsuario, @HashContrasena,
                     @Salt, @Iteraciones, @IdRol)";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    // Agrega los datos del usuario mediante parámetros.
                    comando.Parameters.Add("@NombreCompleto", SqlDbType.NVarChar, 100).Value = usuario.NombreCompleto;
                    comando.Parameters.Add("@NombreUsuario", SqlDbType.NVarChar, 50).Value = usuario.NombreUsuario;
                    comando.Parameters.Add("@HashContrasena", SqlDbType.VarBinary, 32).Value = usuario.HashContrasena;
                    comando.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = usuario.Salt;
                    comando.Parameters.Add("@Iteraciones", SqlDbType.Int).Value = usuario.Iteraciones;
                    comando.Parameters.Add("@IdRol", SqlDbType.Int).Value = usuario.IdRol;

                    conn.Open();

                    // Ejecuta el INSERT y recupera el ID generado.
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        // Actualiza la fecha y hora del último acceso de un usuario.
        public void ActualizarUltimoAcceso(int idUsuario)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE dbo.Usuarios
                    SET UltimoAcceso = SYSDATETIME()
                    WHERE IdUsuario = @IdUsuario";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                    conn.Open();

                    // Ejecuta la actualización del último acceso.
                    comando.ExecuteNonQuery();
                }
            }
        }

        // Obtiene todos los usuarios y sus respectivos roles.
        // Los resultados se utilizan para mostrar el listado de cuentas.
        public List<Usuario> ObtenerTodos()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT u.IdUsuario,
                           u.NombreCompleto,
                           u.NombreUsuario,
                           u.IdRol,
                           r.NombreRol,
                           u.Activo,
                           u.FechaCreacion,
                           u.UltimoAcceso
                    FROM dbo.Usuarios AS u
                    INNER JOIN dbo.Roles AS r
                        ON u.IdRol = r.IdRol
                    ORDER BY u.IdUsuario";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    // Lee los usuarios obtenidos de la consulta.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            // Construye un objeto con los datos de cada usuario.
                            Usuario usuario = new Usuario
                            {
                                IdUsuario = lector.GetInt32(0),
                                NombreCompleto = lector.GetString(1),
                                NombreUsuario = lector.GetString(2),
                                IdRol = lector.GetInt32(3),
                                NombreRol = lector.GetString(4),
                                Activo = lector.GetBoolean(5),
                                FechaCreacion = lector.GetDateTime(6),
                                UltimoAcceso = lector.IsDBNull(7)
                                    ? null
                                    : lector.GetDateTime(7)
                            };

                            usuarios.Add(usuario);
                        }
                    }
                }
            }

            // Devuelve la lista de usuarios encontrados.
            return usuarios;
        }

        // Cambia el estado de una cuenta sin eliminarla de la base de datos.
        public int CambiarEstado(int idUsuario, bool activo)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE dbo.Usuarios
                    SET Activo = @Activo
                    WHERE IdUsuario = @IdUsuario";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                    comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

                    conn.Open();

                    // Devuelve la cantidad de registros modificados.
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // Cuenta cuántos usuarios tienen su cuenta habilitada.
        public int ContarUsuariosActivos()
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT COUNT(*)
                    FROM dbo.Usuarios
                    WHERE Activo = 1";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }
    }
}
