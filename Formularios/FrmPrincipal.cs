
using System;
using System.Windows.Forms;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmPrincipal : Form
    {
        // Conserva los datos del usuario que tiene la sesión activa.
        private Usuario usuarioActual;

        public FrmPrincipal(Usuario usuario)
        {
            InitializeComponent();

            // Guarda el usuario recibido desde el inicio de sesión.
            usuarioActual = usuario;

            // Muestra los datos del usuario autenticado.
            MostrarUsuario();

            // Asocia los botones con sus respectivos eventos.
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            btnUsuarios.Click += btnUsuarios_Click;
            btnIngresos.Click += btnIngresos_Click;
            btnConsultas.Click += btnConsultas_Click;
        }

        // Muestra el nombre y usuario de la persona autenticada.
        private void MostrarUsuario()
        {
            lblBienvenida.Text =
                "Bienvenido(a), " + usuarioActual.NombreCompleto;

            lblUsuario.Text =
                "Usuario: " + usuarioActual.NombreUsuario;
        }

        // Abre el formulario para administrar las cuentas.
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            using (FrmUsuarios formularioUsuarios =
                   new FrmUsuarios(usuarioActual))
            {
                formularioUsuarios.ShowDialog(this);
            }
        }

        // Abre el formulario de registro de ingresos.
        private void btnIngresos_Click(object sender, EventArgs e)
        {
            using (FrmIngresos formularioIngresos =
                   new FrmIngresos(usuarioActual))
            {
                formularioIngresos.ShowDialog(this);
            }
        }

        // Abre el formulario de historial y resumen de ingresos.
        private void btnConsultas_Click(object? sender, EventArgs e)
        {
            using (FrmConsultas formularioConsultas =
                   new FrmConsultas(usuarioActual))
            {
                formularioConsultas.ShowDialog(this);
            }
        }

        // Permite cerrar la sesión y regresar al inicio de sesión.
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea cerrar su sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                // Abre nuevamente el formulario de inicio de sesión.
                using (FrmLogin formularioLogin = new FrmLogin())
                {
                    DialogResult resultado =
                        formularioLogin.ShowDialog(this);

                    if (resultado == DialogResult.OK &&
                        formularioLogin.UsuarioAutenticado != null)
                    {
                        // Actualiza los datos del usuario autenticado.
                        usuarioActual =
                            formularioLogin.UsuarioAutenticado;

                        MostrarUsuario();
                    }
                    else
                    {
                        // Cierra el sistema si se cancela el inicio de sesión.
                        Close();
                    }
                }
            }
        }
    }
}
