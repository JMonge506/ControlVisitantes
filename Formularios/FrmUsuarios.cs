
using System;
using System.Windows.Forms;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmUsuarios : Form
    {
        // Permite utilizar las operaciones de administración de usuarios.
        private readonly UsuarioLogica usuarioLogica = new UsuarioLogica();

        // Conserva los datos del usuario que administra las cuentas.
        private readonly Usuario usuarioActual;

        public FrmUsuarios(Usuario usuario)
        {
            InitializeComponent();

            // Guarda los datos del usuario autenticado.
            usuarioActual = usuario;

            // Configura las columnas del listado de usuarios.
            ConfigurarTabla();

            // Asocia los botones con sus respectivos eventos.
            btnActualizar.Click += btnActualizar_Click;
            btnActivar.Click += btnActivar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnCrearUsuario.Click += btnCrearUsuario_Click;
            btnCerrar.Click += btnCerrar_Click;

            // Carga los usuarios registrados en la base de datos.
            CargarUsuarios();
        }

        // Configura las columnas que se mostrarán en el DataGridView.
        private void ConfigurarTabla()
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Clear();

            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Columna del identificador del usuario.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "IdUsuario",
                Name = "colIdUsuario"
            });

            // Columna del nombre completo.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Nombre completo",
                DataPropertyName = "NombreCompleto",
                Name = "colNombreCompleto"
            });

            // Columna del nombre de usuario.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Usuario",
                DataPropertyName = "NombreUsuario",
                Name = "colNombreUsuario"
            });

            // Columna del rol asignado.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Rol",
                DataPropertyName = "NombreRol",
                Name = "colNombreRol"
            });

            // Columna del estado de la cuenta.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Name = "colEstado"
            });

            // Columna de la fecha de creación.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Fecha de creación",
                DataPropertyName = "FechaCreacion",
                Name = "colFechaCreacion",
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });

            // Columna del último acceso.
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Último acceso",
                DataPropertyName = "UltimoAcceso",
                Name = "colUltimoAcceso",
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });
        }

        // Consulta y muestra los usuarios registrados en SQL Server.
        private void CargarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource =
                    usuarioLogica.ObtenerUsuarios(usuarioActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la lista de usuarios.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Actualiza el listado de usuarios.
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            CargarUsuarios();
        }

        // Obtiene el usuario seleccionado en el DataGridView.
        private Usuario? ObtenerUsuarioSeleccionado()
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                return null;
            }

            return dgvUsuarios.CurrentRow.DataBoundItem as Usuario;
        }

        // Permite activar la cuenta seleccionada.
        private void btnActivar_Click(object? sender, EventArgs e)
        {
            CambiarEstadoSeleccionado(true);
        }

        // Permite desactivar la cuenta seleccionada.
        private void btnDesactivar_Click(object? sender, EventArgs e)
        {
            CambiarEstadoSeleccionado(false);
        }

        // Confirma y realiza el cambio de estado de una cuenta.
        private void CambiarEstadoSeleccionado(bool activo)
        {
            Usuario? usuarioSeleccionado = ObtenerUsuarioSeleccionado();

            // Comprueba que se haya seleccionado una cuenta.
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione un usuario de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string accion = activo ? "activar" : "desactivar";

            // Solicita confirmación antes de modificar la cuenta.
            DialogResult respuesta = MessageBox.Show(
                "¿Desea " + accion + " la cuenta de " +
                usuarioSeleccionado.NombreUsuario + "?",
                "Confirmar operación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Envía la operación a la capa lógica.
                usuarioLogica.CambiarEstadoUsuario(
                    usuarioSeleccionado.IdUsuario,
                    activo,
                    usuarioActual);

                MessageBox.Show(
                    "La cuenta se actualizó correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Actualiza el listado después de la modificación.
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo actualizar la cuenta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Registra un nuevo usuario desde el formulario.
        private void btnCrearUsuario_Click(object? sender, EventArgs e)
        {
            try
            {
                // Envía los datos a la capa lógica para validarlos y guardarlos.
                Usuario nuevoUsuario = usuarioLogica.CrearUsuario(
                    txtNombreCompleto.Text,
                    txtNombreUsuario.Text,
                    txtContrasena.Text,
                    txtConfirmarContrasena.Text,
                    usuarioActual);

                MessageBox.Show(
                    "El usuario se creó correctamente.\n\n" +
                    "Nombre: " + nuevoUsuario.NombreCompleto + "\n" +
                    "Usuario: " + nuevoUsuario.NombreUsuario + "\n" +
                    "Rol: Encargado",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Limpia los campos después de registrar la cuenta.
                txtNombreCompleto.Clear();
                txtNombreUsuario.Clear();
                txtContrasena.Clear();
                txtConfirmarContrasena.Clear();

                // Actualiza el listado para mostrar la nueva cuenta.
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo crear el usuario",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Cierra el formulario de administración de usuarios.
        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
