
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Datos
{
    public class BitacoraDatos
    {
        // Objeto encargado de proporcionar la conexión con SQL Server.
        private readonly Conexion conexion = new Conexion();

        // Guarda una acción realizada dentro del sistema.
        public void Registrar(Bitacora bitacora)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO dbo.BitacoraSistema
                    (
                        IdUsuario,
                        UsuarioIngresado,
                        Accion,
                        TablaAfectada,
                        IdRegistroAfectado,
                        Resultado,
                        Descripcion
                    )
                    VALUES
                    (
                        @IdUsuario,
                        @UsuarioIngresado,
                        @Accion,
                        @TablaAfectada,
                        @IdRegistroAfectado,
                        @Resultado,
                        @Descripcion
                    )";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    // Agrega el identificador del usuario o NULL si no existe.
                    comando.Parameters.Add("@IdUsuario", SqlDbType.Int).Value =
                        bitacora.IdUsuario.HasValue
                        ? bitacora.IdUsuario.Value
                        : DBNull.Value;

                    // Agrega el nombre de usuario cuando corresponda.
                    comando.Parameters.Add("@UsuarioIngresado", SqlDbType.NVarChar, 50).Value =
                        (object?)bitacora.UsuarioIngresado ?? DBNull.Value;

                    // Agrega el tipo de acción realizada.
                    comando.Parameters.Add("@Accion", SqlDbType.NVarChar, 40).Value =
                        bitacora.Accion;

                    // Agrega el nombre de la tabla afectada.
                    comando.Parameters.Add("@TablaAfectada", SqlDbType.NVarChar, 50).Value =
                        (object?)bitacora.TablaAfectada ?? DBNull.Value;

                    // Agrega el identificador del registro afectado.
                    comando.Parameters.Add("@IdRegistroAfectado", SqlDbType.Int).Value =
                        bitacora.IdRegistroAfectado.HasValue
                        ? bitacora.IdRegistroAfectado.Value
                        : DBNull.Value;

                    // Indica si la operación fue exitosa o fallida.
                    comando.Parameters.Add("@Resultado", SqlDbType.NVarChar, 15).Value =
                        bitacora.Resultado;

                    // Agrega una descripción adicional de la operación.
                    comando.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value =
                        (object?)bitacora.Descripcion ?? DBNull.Value;

                    conn.Open();

                    // Ejecuta la inserción del registro en la bitácora.
                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}
