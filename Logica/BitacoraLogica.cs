
using System;
using ControlVisitantes.Datos;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Logica
{
    public class BitacoraLogica
    {
        // Permite utilizar los métodos de acceso a datos de la bitácora.
        private readonly BitacoraDatos bitacoraDatos = new BitacoraDatos();

        // Valida y registra una acción realizada dentro del sistema.
        public void RegistrarAccion(
            int? idUsuario,
            string? usuarioIngresado,
            string accion,
            string? tablaAfectada,
            int? idRegistroAfectado,
            string resultado,
            string? descripcion)
        {
            // Comprueba que se haya indicado el tipo de acción.
            if (string.IsNullOrWhiteSpace(accion))
            {
                throw new ArgumentException("Debe indicar la acción realizada.");
            }

            // Comprueba que el resultado sea uno de los valores permitidos.
            if (resultado != "Exitoso" && resultado != "Fallido")
            {
                throw new ArgumentException("El resultado no es válido.");
            }

            // Comprueba las longitudes permitidas por la base de datos.
            if (accion.Length > 40 ||
                (usuarioIngresado?.Length ?? 0) > 50 ||
                (tablaAfectada?.Length ?? 0) > 50 ||
                (descripcion?.Length ?? 0) > 500)
            {
                throw new ArgumentException(
                    "La información supera la longitud permitida.");
            }

            // Construye el objeto con los datos de la acción realizada.
            Bitacora bitacora = new Bitacora
            {
                IdUsuario = idUsuario,
                UsuarioIngresado = usuarioIngresado,
                FechaHora = DateTime.Now,
                Accion = accion,
                TablaAfectada = tablaAfectada,
                IdRegistroAfectado = idRegistroAfectado,
                Resultado = resultado,
                Descripcion = descripcion
            };

            // Envía el registro a la capa de datos para guardarlo en SQL Server.
            bitacoraDatos.Registrar(bitacora);
        }
    }
}
