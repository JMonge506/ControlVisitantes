
using System;
using System.Windows.Forms;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmLogin : Form
    {
        // Permite utilizar la lógica de autenticación de usuarios.
        private readonly UsuarioLogica usuarioLogica = new UsuarioLogica();

        // Conserva la información del usuario que inició sesión.
        public Usuario? UsuarioAutenticado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();

            // Asocia los botones con sus respectivos eventos.
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            btnSalir.Click += btnSalir_Click;

            // Permite iniciar sesión al presionar Enter.
            AcceptButton = btnIniciarSesion;

            // Permite cerrar el formulario al presionar Escape.
            CancelButton = btnSalir;
        }

        // Comprueba las credenciales e inicia la sesión.
        private void btnIniciarSesion_Click(object? sender, EventArgs e)
        {
            // Comprueba que se hayan ingresado los datos.
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) ||
                string.IsNullOrEmpty(txtContrasena.Text))
            {
                MessageBox.Show(
                    "Ingrese el nombre de usuario y la contraseña.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Envía las credenciales a la capa lógica.
                Usuario? usuario = usuarioLogica.IniciarSesion(
                    txtNombreUsuario.Text,
                    txtContrasena.Text);

                // Comprueba si las credenciales son incorrectas.
                if (usuario == null)
                {
                    MessageBox.Show(
                        "Nombre de usuario o contraseña incorrectos.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtContrasena.Clear();
                    txtContrasena.Focus();

                    return;
                }

                // Conserva la información del usuario autenticado.
                UsuarioAutenticado = usuario;

                // Indica que el inicio de sesión fue exitoso.
                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                // Informa si ocurrió un problema durante la autenticación.
                MessageBox.Show(
                    "No se pudo completar el inicio de sesión.\n" +
                    "Detalle: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Cierra la aplicación desde el formulario de inicio de sesión.
        private void btnSalir_Click(object? sender, EventArgs e)
        {
            UsuarioAutenticado = null;

            DialogResult = DialogResult.Cancel;

            Close();
        }
    }
}
