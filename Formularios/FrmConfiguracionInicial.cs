
using System;
using System.Windows.Forms;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmConfiguracionInicial : Form
    {
        // Permite utilizar la lógica de creación de usuarios.
        private readonly UsuarioLogica usuarioLogica = new UsuarioLogica();

        public FrmConfiguracionInicial()
        {
            InitializeComponent();

            // Asocia el evento Click del botón con su método.
            btnCrearCuenta.Click += btnCrearCuenta_Click;
        }

        // Crea la primera cuenta del sistema.
        private void btnCrearCuenta_Click(object? sender, EventArgs e)
        {
            try
            {
                // Envía los datos del formulario a la capa lógica.
                Usuario usuario = usuarioLogica.CrearPrimerUsuario(
                    txtNombreCompleto.Text,
                    txtNombreUsuario.Text,
                    txtContrasena.Text,
                    txtConfirmarContrasena.Text);

                // Informa que la cuenta fue creada correctamente.
                MessageBox.Show(
                    "La primera cuenta se creó correctamente.\n\n" +
                    "Nombre: " + usuario.NombreCompleto + "\n" +
                    "Usuario: " + usuario.NombreUsuario + "\n" +
                    "R continuación podrá iniciar sesión.",
                    "Configuración completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Indica que la primera cuenta fue creada correctamente.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Muestra los errores de validación o de registro.
                MessageBox.Show(
                    ex.Message,
                    "No se pudo crear la cuenta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
