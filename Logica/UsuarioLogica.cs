
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using ControlVisitantes.Datos;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Logica
{
    public class UsuarioLogica
    {
        // Permite utilizar los métodos de acceso a datos de los usuarios.
        private readonly UsuarioDatos usuarioDatos = new UsuarioDatos();

        // Permite registrar las acciones realizadas en el sistema.
        private readonly BitacoraLogica bitacoraLogica = new BitacoraLogica();

        // Parámetros utilizados para proteger las contraseñas.
        private const int Iteraciones = 600000;
        private const int TamanoSalt = 16;
        private const int TamanoHash = 32;

        // Comprueba si ya existen usuarios registrados.
        public bool HayUsuariosRegistrados()
        {
            return usuarioDatos.ContarUsuarios() > 0;
        }

        // Crea la primera cuenta cuando todavía no existen usuarios.
        public Usuario CrearPrimerUsuario(
            string nombreCompleto,
            string nombreUsuario,
            string contrasena,
            string confirmarContrasena)
        {
            if (usuarioDatos.ContarUsuarios() > 0)
            {
                throw new InvalidOperationException(
                    "La configuración inicial ya fue realizada.");
            }

            // Guarda la primera cuenta del sistema.
            Usuario usuario = GuardarUsuario(
                nombreCompleto,
                nombreUsuario,
                contrasena,
                confirmarContrasena);

            // Registra la configuración inicial en la bitácora.
            bitacoraLogica.RegistrarAccion(
                null,
                usuario.NombreUsuario,
                "ConfiguracionInicial",
                "Usuarios",
                usuario.IdUsuario,
                "Exitoso",
                "Se creó la primera cuenta del sistema.");

            return usuario;
        }

        // Permite que un usuario Encargado cree otra cuenta.
        public Usuario CrearUsuario(
            string nombreCompleto,
            string nombreUsuario,
            string contrasena,
            string confirmarContrasena,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario tenga permisos para administrar cuentas.
            ValidarEncargado(usuarioActual);

            // Guarda la nueva cuenta.
            Usuario nuevoUsuario = GuardarUsuario(
                nombreCompleto,
                nombreUsuario,
                contrasena,
                confirmarContrasena);

            // Registra quién creó la nueva cuenta.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                "UsuarioCreado",
                "Usuarios",
                nuevoUsuario.IdUsuario,
                "Exitoso",
                "Se creó la cuenta del usuario " + nuevoUsuario.NombreUsuario + ".");

            return nuevoUsuario;
        }

        // Valida que el usuario actual tenga una cuenta activa y el rol Encargado.
        private void ValidarEncargado(Usuario usuarioActual)
        {
            if (usuarioActual == null)
            {
                throw new UnauthorizedAccessException(
                    "No hay un usuario autenticado.");
            }

            // Consulta las cuentas para verificar el estado actual del usuario.
            Usuario? registrado = usuarioDatos.ObtenerTodos()
                .FirstOrDefault(u => u.IdUsuario == usuarioActual.IdUsuario);

            if (registrado == null || !registrado.Activo)
            {
                throw new UnauthorizedAccessException(
                    "La cuenta no está activa o no existe.");
            }

            // Comprueba que el usuario tenga el rol Encargado.
            int idRol = usuarioDatos.ObtenerIdRol("Encargado");

            if (registrado.IdRol != idRol)
            {
                throw new UnauthorizedAccessException(
                    "No tiene permisos para realizar esta operación.");
            }
        }

        // Valida los datos, genera el hash y guarda el nuevo usuario.
        private Usuario GuardarUsuario(
            string nombreCompleto,
            string nombreUsuario,
            string contrasena,
            string confirmarContrasena)
        {
            nombreCompleto = nombreCompleto.Trim();
            nombreUsuario = nombreUsuario.Trim();

            // Comprueba que todos los campos estén completos.
            if (string.IsNullOrWhiteSpace(nombreCompleto) ||
                string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                throw new ArgumentException("Complete todos los campos.");
            }

            // Comprueba las longitudes permitidas y evita espacios en el usuario.
            if (nombreCompleto.Length > 100 ||
                nombreUsuario.Length > 50 ||
                nombreUsuario.Any(char.IsWhiteSpace))
            {
                throw new ArgumentException(
                    "Revise la longitud del nombre o del usuario.");
            }

            // Comprueba la longitud de la contraseña.
            if (contrasena.Length < 10 || contrasena.Length > 128)
            {
                throw new ArgumentException(
                    "La contraseña debe tener entre 10 y 128 caracteres.");
            }

            // Verifica que ambas contraseñas coincidan.
            if (contrasena != confirmarContrasena)
            {
                throw new ArgumentException(
                    "Las contraseñas no coinciden.");
            }

            // Evita registrar nombres de usuario duplicados.
            if (usuarioDatos.ExisteNombreUsuario(nombreUsuario))
            {
                throw new InvalidOperationException(
                    "Ese nombre de usuario ya está registrado.");
            }

            // Obtiene el identificador del rol Encargado.
            int idRol = usuarioDatos.ObtenerIdRol("Encargado");

            // Genera un valor aleatorio para proteger la contraseña.
            byte[] salt = RandomNumberGenerator.GetBytes(TamanoSalt);

            // Calcula el hash de la contraseña mediante PBKDF2.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                salt,
                Iteraciones,
                HashAlgorithmName.SHA256,
                TamanoHash);

            // Construye el objeto con los datos del nuevo usuario.
            Usuario usuario = new Usuario
            {
                NombreCompleto = nombreCompleto,
                NombreUsuario = nombreUsuario,
                HashContrasena = hash,
                Salt = salt,
                Iteraciones = Iteraciones,
                IdRol = idRol,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            // Guarda el usuario y obtiene el identificador generado.
            usuario.IdUsuario = usuarioDatos.Registrar(usuario);

            return usuario;
        }

        // Comprueba las credenciales para permitir el inicio de sesión.
        public Usuario? IniciarSesion(
            string nombreUsuario,
            string contrasena)
        {
            // Evita continuar si faltan datos.
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                return null;
            }

            nombreUsuario = nombreUsuario.Trim();

            // Busca la cuenta en SQL Server.
            Usuario? usuario =
                usuarioDatos.ObtenerPorNombreUsuario(nombreUsuario);

            // Rechaza las cuentas inexistentes o deshabilitadas.
            if (usuario == null || !usuario.Activo)
            {
                RegistrarAcceso(
                    usuario,
                    nombreUsuario,
                    "Fallido",
                    "Credenciales incorrectas o cuenta inactiva.");

                return null;
            }

            // Comprueba que los parámetros almacenados sean válidos.
            if (usuario.Iteraciones < Iteraciones ||
                usuario.Iteraciones > 2000000 ||
                usuario.Salt.Length != TamanoSalt ||
                usuario.HashContrasena.Length != TamanoHash)
            {
                RegistrarAcceso(
                    usuario,
                    nombreUsuario,
                    "Fallido",
                    "No se pudo validar la información de la cuenta.");

                return null;
            }

            // Genera el hash de la contraseña ingresada.
            byte[] hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                usuario.Salt,
                usuario.Iteraciones,
                HashAlgorithmName.SHA256,
                TamanoHash);

            // Compara ambos hashes para verificar la contraseña.
            if (!CryptographicOperations.FixedTimeEquals(
                hashCalculado,
                usuario.HashContrasena))
            {
                RegistrarAcceso(
                    usuario,
                    nombreUsuario,
                    "Fallido",
                    "Contraseña incorrecta.");

                return null;
            }

            // Actualiza la fecha del último acceso.
            usuarioDatos.ActualizarUltimoAcceso(usuario.IdUsuario);

            usuario.UltimoAcceso = DateTime.Now;

            // Registra el inicio de sesión exitoso.
            RegistrarAcceso(
                usuario,
                nombreUsuario,
                "Exitoso",
                "El usuario inició sesión correctamente.");

            return usuario;
        }

        // Registra los intentos de inicio de sesión en la bitácora.
        private void RegistrarAcceso(
            Usuario? usuario,
            string nombreUsuario,
            string resultado,
            string descripcion)
        {
            bitacoraLogica.RegistrarAccion(
                usuario?.IdUsuario,
                nombreUsuario,
                "InicioSesion",
                "Usuarios",
                usuario?.IdUsuario,
                resultado,
                descripcion);
        }

        // Obtiene el listado de usuarios para mostrarlo en el sistema.
        public List<Usuario> ObtenerUsuarios(Usuario usuarioActual)
        {
            // Comprueba que el usuario actual esté autorizado.
            ValidarEncargado(usuarioActual);

            return usuarioDatos.ObtenerTodos();
        }

        // Activa o desactiva una cuenta sin eliminar sus registros.
        public void CambiarEstadoUsuario(
            int idUsuario,
            bool activo,
            Usuario usuarioActual)
        {
            // Comprueba que el usuario actual esté autorizado.
            ValidarEncargado(usuarioActual);

            // Evita que una persona desactive su propia cuenta.
            if (idUsuario == usuarioActual.IdUsuario && !activo)
            {
                throw new InvalidOperationException(
                    "No puede desactivar su propia cuenta.");
            }

            // Busca el usuario que se desea modificar.
            Usuario? usuarioObjetivo = usuarioDatos.ObtenerTodos()
                .FirstOrDefault(u => u.IdUsuario == idUsuario);

            if (usuarioObjetivo == null)
            {
                throw new InvalidOperationException(
                    "El usuario seleccionado no existe.");
            }

            // Comprueba si la cuenta ya tiene el estado solicitado.
            if (usuarioObjetivo.Activo == activo)
            {
                throw new InvalidOperationException(
                    activo
                    ? "La cuenta ya está activa."
                    : "La cuenta ya está desactivada.");
            }

            // Evita desactivar la última cuenta habilitada.
            if (!activo && usuarioDatos.ContarUsuariosActivos() <= 1)
            {
                throw new InvalidOperationException(
                    "No se puede desactivar la última cuenta activa.");
            }

            // Actualiza el estado de la cuenta en SQL Server.
            int resultado = usuarioDatos.CambiarEstado(idUsuario, activo);

            if (resultado == 0)
            {
                throw new InvalidOperationException(
                    "No se pudo actualizar el estado de la cuenta.");
            }

            // Registra la modificación en la bitácora.
            bitacoraLogica.RegistrarAccion(
                usuarioActual.IdUsuario,
                usuarioActual.NombreUsuario,
                activo ? "UsuarioActivado" : "UsuarioDesactivado",
                "Usuarios",
                idUsuario,
                "Exitoso",
                activo
                ? "Se activó la cuenta de " + usuarioObjetivo.NombreUsuario + "."
                : "Se desactivó la cuenta de " + usuarioObjetivo.NombreUsuario + ".");
        }
    }
}
