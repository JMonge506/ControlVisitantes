
using System;

namespace ControlVisitantes.Modelos
{
    public class Usuario
    {
        // Identificador único del usuario.
        public int IdUsuario { get; set; }

        // Nombre completo de la persona.
        public string NombreCompleto { get; set; } = string.Empty;

        // Nombre utilizado para iniciar sesión.
        public string NombreUsuario { get; set; } = string.Empty;

        // Hash de la contraseña almacenado en la base de datos.
        public byte[] HashContrasena { get; set; } = Array.Empty<byte>();

        // Valor aleatorio utilizado para proteger la contraseña.
        public byte[] Salt { get; set; } = Array.Empty<byte>();

        // Cantidad de iteraciones utilizadas para generar el hash.
        public int Iteraciones { get; set; }

        // Identificador del rol asignado al usuario.
        public int IdRol { get; set; }

        // Nombre del rol asignado al usuario.
        public string NombreRol { get; set; } = string.Empty;

        // Indica si la cuenta está habilitada.
        public bool Activo { get; set; }

        // Fecha en que se creó la cuenta.
        public DateTime FechaCreacion { get; set; }

        // Fecha del último inicio de sesión.
        public DateTime? UltimoAcceso { get; set; }

        // Devuelve el estado de la cuenta en formato de texto.
        public string Estado => Activo ? "Activo" : "Inactivo";
    }
}
