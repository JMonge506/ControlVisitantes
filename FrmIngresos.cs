using System;
using System.Windows.Forms;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmIngresos : Form
    {
        // Permite utilizar las operaciones de registro de ingresos.
        private readonly IngresoLogica ingresoLogica = new IngresoLogica();

        // Conserva los datos del usuario que realiza los registros.
        private Usuario? usuarioActual;

        // Constructor utilizado por el diseñador de Windows Forms.
        public FrmIngresos()
        {
            InitializeComponent();

            // Asocia el botón Limpiar con su evento.
            btnLimpiar.Click += btnLimpiar_Click;
        }

        // Constructor que recibe el usuario autenticado.
        public FrmIngresos(Usuario usuario) : this()
        {
            usuarioActual = usuario;

            // Consulta los tipos de visitantes disponibles.
            CargarTiposVisitante();

            // Consulta los métodos de pago disponibles.
            CargarMetodosPago();
        }

        // Consulta y carga los tipos de visitantes desde SQL Server.
        private void CargarTiposVisitante()
        {
            try
            {
                cmbTipoVisitante.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbTipoVisitante.DataSource =
                    ingresoLogica.ObtenerTiposVisitante(usuarioActual!);

                cmbTipoVisitante.DisplayMember = "Nombre";
                cmbTipoVisitante.ValueMember = "IdTipoVisitante";

                // Evita seleccionar automáticamente una opción.
                cmbTipoVisitante.SelectedIndex = -1;

                CalcularMonto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los tipos de visitantes.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Consulta y carga los métodos de pago desde SQL Server.
        private void CargarMetodosPago()
        {
            try
            {
                cmbMetodoPago.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbMetodoPago.DataSource =
                    ingresoLogica.ObtenerMetodosPago(usuarioActual!);

                cmbMetodoPago.DisplayMember = "Nombre";
                cmbMetodoPago.ValueMember = "IdMetodoPago";

                // Evita seleccionar automáticamente un método de pago.
                cmbMetodoPago.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los métodos de pago.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Calcula y muestra la tarifa y el monto total del ingreso.
        private void CalcularMonto()
        {
            TipoVisitante? tipoVisitante =
                cmbTipoVisitante.SelectedItem as TipoVisitante;

            // Comprueba que exista un tipo de visitante seleccionado.
            if (tipoVisitante == null)
            {
                lblTarifa.Text = "Tarifa por persona: ₡0";
                lblMontoTotal.Text = "Monto total: ₡0";

                return;
            }

            // Obtiene la tarifa desde el tipo de visitante seleccionado.
            decimal tarifa = tipoVisitante.Tarifa;

            // Calcula el monto según la cantidad de personas.
            decimal total = tarifa * nudCantidad.Value;

            lblTarifa.Text =
                "Tarifa por persona: ₡" + tarifa.ToString("N2");

            lblMontoTotal.Text =
                "Monto total: ₡" + total.ToString("N2");
        }

        // Actualiza los montos cuando cambia el tipo de visitante.
        private void cmbTipoVisitante_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CalcularMonto();
        }

        // Actualiza el monto total cuando cambia la cantidad de personas.
        private void nudCantidad_ValueChanged(
            object sender, EventArgs e)
        {
            CalcularMonto();
        }

        // Registra un nuevo ingreso mediante la capa lógica.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Comprueba que se haya seleccionado un tipo de visitante.
            TipoVisitante? tipoVisitante =
                cmbTipoVisitante.SelectedItem as TipoVisitante;

            if (tipoVisitante == null)
            {
                MessageBox.Show(
                    "Seleccione el tipo de visitante.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Comprueba que se haya seleccionado un método de pago.
            MetodoPago? metodoPago =
                cmbMetodoPago.SelectedItem as MetodoPago;

            if (metodoPago == null)
            {
                MessageBox.Show(
                    "Seleccione el método de pago.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Comprueba que exista un usuario autenticado.
            if (usuarioActual == null)
            {
                MessageBox.Show(
                    "No existe un usuario autenticado.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Envía los datos a la capa lógica para registrarlos.
                Ingreso ingreso = ingresoLogica.RegistrarIngreso(
                    tipoVisitante.IdTipoVisitante,
                    (int)nudCantidad.Value,
                    metodoPago.IdMetodoPago,
                    usuarioActual);

                // Muestra la información del ingreso registrado.
                MessageBox.Show(
                    "Ingreso registrado correctamente.\n\n" +
                    "Tipo: " + ingreso.TipoVisitante + "\n" +
                    "Cantidad: " + ingreso.CantidadPersonas + "\n" +
                    "Tarifa por persona: ₡" +
                    ingreso.TarifaPorPersona.ToString("N2") + "\n" +
                    "Método de pago: " + ingreso.MetodoPago + "\n" +
                    "Total: ₡" + ingreso.MontoTotal.ToString("N2") + "\n" +
                    "Responsable: " + usuarioActual.NombreCompleto,
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Limpia los controles después del registro.
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar el ingreso.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Limpia los campos del formulario.
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Restablece las selecciones y los montos del formulario.
        private void LimpiarCampos()
        {
            cmbTipoVisitante.SelectedIndex = -1;
            cmbMetodoPago.SelectedIndex = -1;
            nudCantidad.Value = 1;

            CalcularMonto();
        }

        // Cierra el formulario de registro de ingresos.
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
