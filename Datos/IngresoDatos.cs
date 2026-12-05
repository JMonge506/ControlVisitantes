using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Datos
{
    public class IngresoDatos
    {
        // Permite establecer la conexión con SQL Server.
        private readonly Conexion conexion = new Conexion();

        // Consulta base para obtener los ingresos con sus datos relacionados.
        private const string ConsultaBase = @"
            SELECT
                i.IdIngreso,
                i.FechaIngreso,
                i.IdTipoVisitante,
                tv.Nombre AS TipoVisitante,
                i.CantidadPersonas,
                i.TarifaPorPersona,
                i.MontoTotal,
                i.IdMetodoPago,
                mp.Nombre AS MetodoPago,
                i.IdUsuarioRegistro,
                ur.NombreCompleto AS NombreUsuarioRegistro,
                ur.NombreUsuario AS UsuarioRegistro,
                i.Estado,
                i.FechaAnulacion,
                i.IdUsuarioAnulacion,
                ua.NombreCompleto AS NombreUsuarioAnulacion
            FROM dbo.Ingresos AS i
            INNER JOIN dbo.TiposVisitante AS tv
                ON i.IdTipoVisitante = tv.IdTipoVisitante
            INNER JOIN dbo.MetodosPago AS mp
                ON i.IdMetodoPago = mp.IdMetodoPago
            INNER JOIN dbo.Usuarios AS ur
                ON i.IdUsuarioRegistro = ur.IdUsuario
            LEFT JOIN dbo.Usuarios AS ua
                ON i.IdUsuarioAnulacion = ua.IdUsuario";

        // Obtiene los tipos de visitantes que están habilitados.
        public List<TipoVisitante> ObtenerTiposVisitante()
        {
            List<TipoVisitante> tipos = new List<TipoVisitante>();

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT IdTipoVisitante, Nombre, Tarifa, Activo
                    FROM dbo.TiposVisitante
                    WHERE Activo = 1
                    ORDER BY Nombre";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    // Lee los tipos de visitantes obtenidos de SQL Server.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            TipoVisitante tipo = new TipoVisitante
                            {
                                IdTipoVisitante = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Tarifa = lector.GetDecimal(2),
                                Activo = lector.GetBoolean(3)
                            };

                            tipos.Add(tipo);
                        }
                    }
                }
            }

            return tipos;
        }

        // Obtiene los métodos de pago que están habilitados.
        public List<MetodoPago> ObtenerMetodosPago()
        {
            List<MetodoPago> metodos = new List<MetodoPago>();

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    SELECT IdMetodoPago, Nombre, Activo
                    FROM dbo.MetodosPago
                    WHERE Activo = 1
                    ORDER BY Nombre";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    // Lee los métodos de pago obtenidos de SQL Server.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            MetodoPago metodo = new MetodoPago
                            {
                                IdMetodoPago = lector.GetInt32(0),
                                Nombre = lector.GetString(1),
                                Activo = lector.GetBoolean(2)
                            };

                            metodos.Add(metodo);
                        }
                    }
                }
            }

            return metodos;
        }

        // Registra un nuevo ingreso y devuelve el identificador generado.
        public int Registrar(Ingreso ingreso)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    INSERT INTO dbo.Ingresos
                    (
                        IdTipoVisitante,
                        CantidadPersonas,
                        TarifaPorPersona,
                        IdMetodoPago,
                        IdUsuarioRegistro
                    )
                    OUTPUT INSERTED.IdIngreso
                    VALUES
                    (
                        @IdTipoVisitante,
                        @CantidadPersonas,
                        @TarifaPorPersona,
                        @IdMetodoPago,
                        @IdUsuarioRegistro
                    )";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    // Envía los datos del ingreso mediante parámetros.
                    comando.Parameters.Add("@IdTipoVisitante", SqlDbType.Int).Value =
                        ingreso.IdTipoVisitante;

                    comando.Parameters.Add("@CantidadPersonas", SqlDbType.Int).Value =
                        ingreso.CantidadPersonas;

                    comando.Parameters.Add("@TarifaPorPersona", SqlDbType.Decimal).Value =
                        ingreso.TarifaPorPersona;

                    comando.Parameters["@TarifaPorPersona"].Precision = 10;
                    comando.Parameters["@TarifaPorPersona"].Scale = 2;

                    comando.Parameters.Add("@IdMetodoPago", SqlDbType.Int).Value =
                        ingreso.IdMetodoPago;

                    comando.Parameters.Add("@IdUsuarioRegistro", SqlDbType.Int).Value =
                        ingreso.IdUsuarioRegistro;

                    conn.Open();

                    // SQL Server genera el monto total y el ID del ingreso.
                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        // Obtiene todos los ingresos registrados.
        public List<Ingreso> ObtenerTodos()
        {
            List<Ingreso> ingresos = new List<Ingreso>();

            string consulta = ConsultaBase +
                " ORDER BY i.FechaIngreso DESC, i.IdIngreso DESC";

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    conn.Open();

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ingresos.Add(LeerIngreso(lector));
                        }
                    }
                }
            }

            return ingresos;
        }

        // Busca ingresos utilizando texto, fechas, tipo de visitante y estado.
        public List<Ingreso> Buscar(
            string criterio,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            int? idTipoVisitante,
            string estado)
        {
            List<Ingreso> ingresos = new List<Ingreso>();

            string consulta = ConsultaBase + @"
                WHERE
                    (
                        @Criterio = N''
                        OR CONVERT(NVARCHAR(20), i.IdIngreso)
                            LIKE N'%' + @Criterio + N'%'
                        OR tv.Nombre LIKE N'%' + @Criterio + N'%'
                        OR mp.Nombre LIKE N'%' + @Criterio + N'%'
                        OR ur.NombreUsuario LIKE N'%' + @Criterio + N'%'
                        OR ur.NombreCompleto LIKE N'%' + @Criterio + N'%'
                    )
                    AND
                    (
                        @FechaDesde IS NULL
                        OR i.FechaIngreso >= @FechaDesde
                    )
                    AND
                    (
                        @FechaHasta IS NULL
                        OR i.FechaIngreso < DATEADD(DAY, 1, CONVERT(DATE, @FechaHasta))
                    )
                    AND
                    (
                        @IdTipoVisitante IS NULL
                        OR i.IdTipoVisitante = @IdTipoVisitante
                    )
                    AND
                    (
                        @Estado = N'Todos'
                        OR i.Estado = @Estado
                    )
                ORDER BY i.FechaIngreso DESC, i.IdIngreso DESC";

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    // Agrega los criterios de búsqueda mediante parámetros.
                    comando.Parameters.Add("@Criterio", SqlDbType.NVarChar, 100).Value =
                        criterio.Trim();

                    comando.Parameters.Add("@FechaDesde", SqlDbType.DateTime2).Value =
                        (object?)fechaDesde ?? DBNull.Value;

                    comando.Parameters.Add("@FechaHasta", SqlDbType.DateTime2).Value =
                        (object?)fechaHasta ?? DBNull.Value;

                    comando.Parameters.Add("@IdTipoVisitante", SqlDbType.Int).Value =
                        (object?)idTipoVisitante ?? DBNull.Value;

                    comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 15).Value =
                        estado;

                    conn.Open();

                    // Obtiene los registros que coinciden con los filtros.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ingresos.Add(LeerIngreso(lector));
                        }
                    }
                }
            }

            return ingresos;
        }

        // Obtiene un ingreso específico mediante su identificador.
        public Ingreso? ObtenerPorId(int idIngreso)
        {
            string consulta = ConsultaBase +
                " WHERE i.IdIngreso = @IdIngreso";

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@IdIngreso", SqlDbType.Int).Value =
                        idIngreso;

                    conn.Open();

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            return LeerIngreso(lector);
                        }
                    }
                }
            }

            return null;
        }

        // Modifica los datos de un ingreso que todavía esté activo.
        public int Modificar(Ingreso ingreso)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE dbo.Ingresos
                    SET
                        IdTipoVisitante = @IdTipoVisitante,
                        CantidadPersonas = @CantidadPersonas,
                        TarifaPorPersona = @TarifaPorPersona,
                        IdMetodoPago = @IdMetodoPago
                    WHERE IdIngreso = @IdIngreso
                      AND Estado = N'Activo'";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@IdIngreso", SqlDbType.Int).Value =
                        ingreso.IdIngreso;

                    comando.Parameters.Add("@IdTipoVisitante", SqlDbType.Int).Value =
                        ingreso.IdTipoVisitante;

                    comando.Parameters.Add("@CantidadPersonas", SqlDbType.Int).Value =
                        ingreso.CantidadPersonas;

                    comando.Parameters.Add("@TarifaPorPersona", SqlDbType.Decimal).Value =
                        ingreso.TarifaPorPersona;

                    comando.Parameters["@TarifaPorPersona"].Precision = 10;
                    comando.Parameters["@TarifaPorPersona"].Scale = 2;

                    comando.Parameters.Add("@IdMetodoPago", SqlDbType.Int).Value =
                        ingreso.IdMetodoPago;

                    conn.Open();

                    // Devuelve la cantidad de registros modificados.
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // Anula un ingreso sin eliminarlo físicamente de la base de datos.
        public int Anular(int idIngreso, int idUsuarioAnulacion)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    UPDATE dbo.Ingresos
                    SET
                        Estado = N'Anulado',
                        FechaAnulacion = SYSDATETIME(),
                        IdUsuarioAnulacion = @IdUsuarioAnulacion
                    WHERE IdIngreso = @IdIngreso
                      AND Estado = N'Activo'";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@IdIngreso", SqlDbType.Int).Value =
                        idIngreso;

                    comando.Parameters.Add("@IdUsuarioAnulacion", SqlDbType.Int).Value =
                        idUsuarioAnulacion;

                    conn.Open();

                    // Devuelve la cantidad de registros anulados.
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // Elimina físicamente un ingreso que ya fue anulado.
        public int Eliminar(int idIngreso)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                string consulta = @"
                    DELETE FROM dbo.Ingresos
                    WHERE IdIngreso = @IdIngreso
                      AND Estado = N'Anulado'";

                using (SqlCommand comando = new SqlCommand(consulta, conn))
                {
                    comando.Parameters.Add("@IdIngreso", SqlDbType.Int).Value =
                        idIngreso;

                    conn.Open();

                    // Devuelve la cantidad de registros eliminados.
                    return comando.ExecuteNonQuery();
                }
            }
        }

        // Obtiene el resumen general y la cantidad de visitantes por tipo.
        public ResumenIngresos ObtenerResumen(
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            ResumenIngresos resumen = new ResumenIngresos();

            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                // Consulta los totales generales de los ingresos activos.
                string consultaGeneral = @"
                    SELECT
                        COUNT(*) AS TotalIngresos,
                        ISNULL(SUM(CantidadPersonas), 0) AS TotalPersonas,
                        ISNULL(SUM(MontoTotal), 0) AS MontoRecaudado
                    FROM dbo.Ingresos
                    WHERE Estado = N'Activo'
                    AND
                    (
                        @FechaDesde IS NULL
                        OR FechaIngreso >= @FechaDesde
                    )
                    AND
                    (
                        @FechaHasta IS NULL
                        OR FechaIngreso < DATEADD(DAY, 1, CONVERT(DATE, @FechaHasta))
                    )";

                using (SqlCommand comando = new SqlCommand(consultaGeneral, conn))
                {
                    // Agrega los filtros de fecha.
                    comando.Parameters.Add("@FechaDesde", SqlDbType.DateTime2).Value =
                        (object?)fechaDesde ?? DBNull.Value;

                    comando.Parameters.Add("@FechaHasta", SqlDbType.DateTime2).Value =
                        (object?)fechaHasta ?? DBNull.Value;

                    // Lee los totales obtenidos.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            resumen.TotalIngresos = lector.GetInt32(0);
                            resumen.TotalPersonas = lector.GetInt32(1);
                            resumen.MontoRecaudado = lector.GetDecimal(2);
                        }
                    }
                }

                // Consulta los visitantes y la recaudación agrupados por tipo.
                string consultaTipos = @"
                    SELECT
                        tv.Nombre AS TipoVisitante,
                        ISNULL(SUM(i.CantidadPersonas), 0) AS CantidadPersonas,
                        ISNULL(SUM(i.MontoTotal), 0) AS MontoRecaudado
                    FROM dbo.TiposVisitante AS tv
                    LEFT JOIN dbo.Ingresos AS i
                        ON tv.IdTipoVisitante = i.IdTipoVisitante
                        AND i.Estado = N'Activo'
                        AND
                        (
                            @FechaDesde IS NULL
                            OR i.FechaIngreso >= @FechaDesde
                        )
                        AND
                        (
                            @FechaHasta IS NULL
                            OR i.FechaIngreso < DATEADD(DAY, 1, CONVERT(DATE, @FechaHasta))
                        )
                    GROUP BY tv.IdTipoVisitante, tv.Nombre
                    ORDER BY tv.Nombre";

                using (SqlCommand comando = new SqlCommand(consultaTipos, conn))
                {
                    // Agrega nuevamente los filtros de fecha.
                    comando.Parameters.Add("@FechaDesde", SqlDbType.DateTime2).Value =
                        (object?)fechaDesde ?? DBNull.Value;

                    comando.Parameters.Add("@FechaHasta", SqlDbType.DateTime2).Value =
                        (object?)fechaHasta ?? DBNull.Value;

                    // Lee el resumen correspondiente a cada tipo de visitante.
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ResumenTipoVisitante tipo = new ResumenTipoVisitante
                            {
                                TipoVisitante = lector.GetString(0),
                                CantidadPersonas = lector.GetInt32(1),
                                MontoRecaudado = lector.GetDecimal(2)
                            };

                            resumen.VisitantesPorTipo.Add(tipo);
                        }
                    }
                }
            }

            return resumen;
        }

        // Convierte una fila de SQL Server en un objeto Ingreso.
        private Ingreso LeerIngreso(SqlDataReader lector)
        {
            return new Ingreso
            {
                IdIngreso = lector.GetInt32(0),
                FechaIngreso = lector.GetDateTime(1),
                IdTipoVisitante = lector.GetInt32(2),
                TipoVisitante = lector.GetString(3),
                CantidadPersonas = lector.GetInt32(4),
                TarifaPorPersona = lector.GetDecimal(5),
                MontoTotal = lector.GetDecimal(6),
                IdMetodoPago = lector.GetInt32(7),
                MetodoPago = lector.GetString(8),
                IdUsuarioRegistro = lector.GetInt32(9),
                NombreUsuarioRegistro = lector.GetString(10),
                UsuarioRegistro = lector.GetString(11),
                Estado = lector.GetString(12),
                FechaAnulacion = lector.IsDBNull(13)
                    ? null
                    : lector.GetDateTime(13),
                IdUsuarioAnulacion = lector.IsDBNull(14)
                    ? null
                    : lector.GetInt32(14),
                NombreUsuarioAnulacion = lector.IsDBNull(15)
                    ? null
                    : lector.GetString(15)
            };
        }
    }
}