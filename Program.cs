
using System;
using System.Windows.Forms;
using ControlVisitantes.Formularios;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Inicializa la configuración de Windows Forms.
            ApplicationConfiguration.Initialize();

            try
            {
                // Permite consultar si existen usuarios registrados.
                UsuarioLogica usuarioLogica = new UsuarioLogica();

                // Comprueba si se necesita realizar la configuración inicial.
                if (!usuarioLogica.HayUsuariosRegistrados())
                {
                    using (FrmConfiguracionInicial formularioConfiguracion =
                           new FrmConfiguracionInicial())
                    {
                        // Si no se completa la configuración, cierra la aplicación.
                        if (formularioConfiguracion.ShowDialog() != DialogResult.OK)
                        {
                            return;
                        }
                    }
                }

                Usuario? usuarioAutenticado;

                // Muestra el formulario de inicio de sesión.
                using (FrmLogin formularioLogin = new FrmLogin())
                {
                    if (formularioLogin.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    // Recupera la información del usuario autenticado.
                    usuarioAutenticado = formularioLogin.UsuarioAutenticado;
                }

                // Comprueba que se haya autenticado un usuario.
                if (usuarioAutenticado == null)
                {
                    return;
                }

                // Inicia la aplicación mostrando la pantalla principal.
                Application.Run(new FrmPrincipal(usuarioAutenticado));
            }
            catch (Exception ex)
            {
                // Informa si ocurre un problema durante el inicio del sistema.
                MessageBox.Show(
                    "No se pudo iniciar el sistema.\n\nDetalle: " + ex.Message,
                    "Error de inicio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
