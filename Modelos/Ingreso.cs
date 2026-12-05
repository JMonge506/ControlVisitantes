
using System;

namespace ControlVisitantes.Modelos
{
    public class Ingreso
    {
        // Identificador único del ingreso.
        public int IdIngreso { get; set; }

        // Fecha y hora en que se registró el ingreso.
        public DateTime FechaIngreso { get; set; }

        // Identificador del tipo de visitante.
        public int IdTipoVisitante { get; set; }

        // Nombre del tipo de visitante.
        public string TipoVisitante { get; set; } = string.Empty;

        // Cantidad de personas que ingresan.
        public int CantidadPersonas { get; set; }

        // Tarifa aplicada a cada persona.
        public decimal TarifaPorPersona { get; set; }

        // Monto total calculado por SQL Server.
        public decimal MontoTotal { get; set; }

        // Identificador del método de pago.
        public int IdMetodoPago { get; set; }

        // Nombre del método de pago.
        public string MetodoPago { get; set; } = string.Empty;

        // Identificador del usuario que registró el ingreso.
        public int IdUsuarioRegistro { get; set; }

        // Nombre completo del usuario que realizó el registro.
        public string NombreUsuarioRegistro { get; set; } = string.Empty;

        // Nombre de usuario de la persona que realizó el registro.
        public string UsuarioRegistro { get; set; } = string.Empty;

        // Estado actual del ingreso: Activo o Anulado.
        public string Estado { get; set; } = "Activo";

        // Fecha y hora en que se anuló el ingreso.
        public DateTime? FechaAnulacion { get; set; }

        // Identificador del usuario que realizó la anulación.
        public int? IdUsuarioAnulacion { get; set; }

        // Nombre completo del usuario que anuló el ingreso.
        public string? NombreUsuarioAnulacion { get; set; }
    }
}
