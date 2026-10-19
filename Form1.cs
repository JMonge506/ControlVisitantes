using Microsoft.Data.SqlClient;

namespace ControlVisitantes
{
    public partial class Form1 : Form
    {
        private string cadenaConexion =
            @"Server=DESKTOP-0IDDMC9\SQLEXPRESS;Database=ControlVisitantes;Integrated Security=True;TrustServerCertificate=True;";
        public Form1()
        {
            InitializeComponent();
        }

        private void CalcularMonto()
        {
            if (cmbTipoVisitante.SelectedIndex == -1)
            {
                lblTarifa.Text = "Tarifa por persona: ₡0";
                lblMontoTotal.Text = "Monto total: ₡0";
                return;
            }

            decimal tarifa;

            if (cmbTipoVisitante.Text == "Nacional")
            {
                tarifa = 1500;
            }
            else
            {
                tarifa = 3000;
            }

            decimal total = tarifa * nudCantidad.Value;

            lblTarifa.Text = "Tarifa por persona: ₡" + tarifa;
            lblMontoTotal.Text = "Monto total: ₡" + total;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmbTipoVisitante_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularMonto();
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            CalcularMonto();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // 1. Validar que se haya seleccionado el tipo de visitante
            if (cmbTipoVisitante.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el tipo de visitante.");
                return;
            }

            // 2. Validar que se haya seleccionado el método de pago
            if (cmbMetodoPago.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el método de pago.");
                return;
            }

            // 3. Obtener los datos del formulario
            string tipoVisitante = cmbTipoVisitante.Text;
            int cantidad = (int)nudCantidad.Value;
            string metodoPago = cmbMetodoPago.Text;

            decimal tarifa;

            if (tipoVisitante == "Nacional")
            {
                tarifa = 1500m;
            }
            else
            {
                tarifa = 3000m;
            }

            decimal total = tarifa * cantidad;

            // 4. Guardar el ingreso en SQL Server
            try
            {
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    string consulta = @"
                INSERT INTO dbo.Ingresos
                (TipoVisitante, CantidadPersonas, TarifaPorPersona,
                 MontoTotal, MetodoPago)
                VALUES
                (@TipoVisitante, @CantidadPersonas, @TarifaPorPersona,
                 @MontoTotal, @MetodoPago);";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@TipoVisitante", tipoVisitante);
                        comando.Parameters.AddWithValue("@CantidadPersonas", cantidad);
                        comando.Parameters.AddWithValue("@TarifaPorPersona", tarifa);
                        comando.Parameters.AddWithValue("@MontoTotal", total);
                        comando.Parameters.AddWithValue("@MetodoPago", metodoPago);

                        conexion.Open();
                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Ingreso registrado correctamente.\n" +
                    "Tipo: " + tipoVisitante + "\n" +
                    "Cantidad: " + cantidad + "\n" +
                    "Total: ₡" + total,
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar el ingreso.\nDetalle: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

