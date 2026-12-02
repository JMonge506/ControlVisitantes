
using System;

namespace ControlVisitantes.Modelos
{
    public class Bitacora
    {
        // Identificador único del registro de bitácora.
        public long IdBitacora { get; set; }

        // Identificador del usuario que realizó la acción.
        // Puede ser null cuando no existe una sesión iniciada.
        public int? IdUsuario { get; set; }

        // Nombre de usuario ingresado durante el inicio de sesión.
        public string? UsuarioIngresado { get; set; }

        // Fecha y hora en que ocurrió la acción.
        public DateTime FechaHora { get; set; }

        // Nombre de la acción realizada.
        public string Accion { get; set; } = string.Empty;

        // Tabla donde se realizó la operación.
        public string? TablaAfectada { get; set; }

        // Identificador del registro que fue modificado.
        public int? IdRegistroAfectado { get; set; }

        // Resultado de la operación: Exitoso o Fallido.
        public string Resultado { get; set; } = string.Empty;

        // Información adicional sobre la acción realizada.
        public string? Descripcion { get; set; }
    }
}
