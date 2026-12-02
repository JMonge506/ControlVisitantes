
using Microsoft.Data.SqlClient;

namespace ControlVisitantes.Datos
{
    public class Conexion
    {
        private readonly string cadenaConexion =
            @"Server=DESKTOP-0IDDMC9\SQLEXPRESS;Database=ControlVisitantes;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
