using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ControlVisitantes.Logica;
using ControlVisitantes.Modelos;

namespace ControlVisitantes.Formularios
{
    public partial class FrmConsultas : Form
    {
        // Permite realizar las consultas y operaciones sobre los ingresos.
        private readonly IngresoLogica ingresoLogica = new IngresoLogica();

        // Conserva los datos del usuario autenticado.
        private readonly Usuario usuarioActual;

        // Almacena los tipos de visitantes y métodos de pago disponibles.
        private List<TipoVisitante> tiposVisitante = new List<TipoVisitante>();
        private List<MetodoPago> metodosPago = new List<MetodoPago>();

        // Indica si se está modificando un registro.
        private bool modoEdicion = false;

        // Constructor utilizado por el diseñador.
        public FrmConsultas()
        {
            InitializeComponent();

            // Asocia los botones con sus respectivos eventos.
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnModificar.Click += btnModificar_Click;
            btnAnular.Click += btnAnular_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnCerrar.Click += btnCerrar_Click;
            btnConsultarResumen.Click += btnConsultarResumen_Click;

            // Configura los controles de fechas.
            dtpDesde.ShowCheckBox = true;
            dtpHasta.ShowCheckBox = true;
            dtpResumenDesde.ShowCheckBox = true;
            dtpResumenHasta.ShowCheckBox = true;

            dtpDesde.Checked = false;
            dtpHasta.Checked = false;
            dtpResumenDesde.Checked = false;
            dtpResumenHasta.Checked = false;
        }

        // Constructor que recibe al usuario autenticado.
        public FrmConsultas(Usuario usuario) : this()
        {
            usuarioActual = usuario;

            // Carga los datos necesarios para las dos pestañas.
            CargarDatos();
        }

        // Carga los catálogos y configura las tablas.
        private void CargarDatos()
        {
            try
            {
                // Obtiene los tipos de visitantes disponibles.
                tiposVisitante =
                    ingresoLogica.ObtenerTiposVisitante(usuarioActual);

                // Obtiene los métodos de pago disponibles.
                metodosPago =
                    ingresoLogica.ObtenerMetodosPago(usuarioActual);

                // Configura las tablas y los filtros.
                ConfigurarTablaIngresos();
                ConfigurarTablaResumen();
                CargarFiltroTipo();
                CargarFiltroEstado();

                // Consulta los ingresos y el resumen inicial.
                CargarHistorial();
                CargarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar la información.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Configura las columnas del historial de ingresos.
        private void ConfigurarTablaIngresos()
        {
            dgvIngresos.AutoGenerateColumns = false;
            dgvIngresos.Columns.Clear();

            dgvIngresos.ReadOnly = true;
            dgvIngresos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.MultiSelect = false;
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Columna del identificador del ingreso.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "IdIngreso",
                Name = "colIdIngreso",
                ReadOnly = true
            });

            // Columna de fecha y hora del ingreso.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Fecha",
                DataPropertyName = "FechaIngreso",
                Name = "colFechaIngreso",
                ReadOnly = true,
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });

            // Columna del tipo de visitante.
            DataGridViewComboBoxColumn columnaTipo =
                new DataGridViewComboBoxColumn
                {
                    HeaderText = "Tipo visitante",
                    DataPropertyName = "IdTipoVisitante",
                    Name = "colTipoVisitante",
                    DataSource = tiposVisitante,
                    DisplayMember = "Nombre",
                    ValueMember = "IdTipoVisitante",
                    ReadOnly = true,
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                };

            dgvIngresos.Columns.Add(columnaTipo);

            // Columna de cantidad de personas.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad",
                DataPropertyName = "CantidadPersonas",
                Name = "colCantidad",
                ReadOnly = true
            });

            // Columna de tarifa por persona.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tarifa",
                DataPropertyName = "TarifaPorPersona",
                Name = "colTarifa",
                ReadOnly = true,
                DefaultCellStyle = { Format = "N2" }
            });

            // Columna del monto total.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Total",
                DataPropertyName = "MontoTotal",
                Name = "colMontoTotal",
                ReadOnly = true,
                DefaultCellStyle = { Format = "N2" }
            });

            // Columna del método de pago.
            DataGridViewComboBoxColumn columnaMetodo =
                new DataGridViewComboBoxColumn
                {
                    HeaderText = "Método de pago",
                    DataPropertyName = "IdMetodoPago",
                    Name = "colMetodoPago",
                    DataSource = metodosPago,
                    DisplayMember = "Nombre",
                    ValueMember = "IdMetodoPago",
                    ReadOnly = true,
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                };

            dgvIngresos.Columns.Add(columnaMetodo);

            // Columna del usuario que realizó el registro.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Registrado por",
                DataPropertyName = "UsuarioRegistro",
                Name = "colUsuarioRegistro",
                ReadOnly = true
            });

            // Columna del estado del ingreso.
            dgvIngresos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                Name = "colEstado",
                ReadOnly = true
            });
        }

        // Configura las columnas del resumen por tipo de visitante.
        private void ConfigurarTablaResumen()
        {
            dgvResumenTipos.AutoGenerateColumns = false;
            dgvResumenTipos.Columns.Clear();

            dgvResumenTipos.ReadOnly = true;
            dgvResumenTipos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvResumenTipos.MultiSelect = false;
            dgvResumenTipos.AllowUserToAddRows = false;
            dgvResumenTipos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Columna del tipo de visitante.
            dgvResumenTipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tipo de visitante",
                DataPropertyName = "TipoVisitante",
                Name = "colResumenTipo"
            });

            // Columna de cantidad de personas.
            dgvResumenTipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Cantidad de personas",
                DataPropertyName = "CantidadPersonas",
                Name = "colResumenCantidad"
            });

            // Columna del monto recaudado.
            dgvResumenTipos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Monto recaudado",
                DataPropertyName = "MontoRecaudado",
                Name = "colResumenMonto",
                DefaultCellStyle = { Format = "N2" }
            });
        }

        // Carga los tipos de visitantes en el filtro.
        // Incluye la opción Todos para consultar cualquier tipo.
        private void CargarFiltroTipo()
        {
            DataTable tablaTipos = new DataTable();

            tablaTipos.Columns.Add("IdTipoVisitante", typeof(int));
            tablaTipos.Columns.Add("Nombre", typeof(string));

            tablaTipos.Rows.Add(0, "Todos");

            foreach (TipoVisitante tipo in tiposVisitante)
            {
                tablaTipos.Rows.Add(
                    tipo.IdTipoVisitante,
                    tipo.Nombre);
            }

            cmbFiltroTipo.DataSource = tablaTipos;
            cmbFiltroTipo.DisplayMember = "Nombre";
            cmbFiltroTipo.ValueMember = "IdTipoVisitante";
            cmbFiltroTipo.SelectedIndex = 0;
        }

        // Carga los estados disponibles para realizar búsquedas.
        private void CargarFiltroEstado()
        {
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Anulado");

            cmbEstado.SelectedIndex = 0;
        }

        // Consulta los ingresos utilizando los filtros seleccionados.
        private void CargarHistorial()
        {
            try
            {
                // Obtiene el tipo de visitante seleccionado.
                int? idTipoVisitante = null;

                if (cmbFiltroTipo.SelectedValue != null)
                {
                    int id = Convert.ToInt32(cmbFiltroTipo.SelectedValue);

                    if (id > 0)
                    {
                        idTipoVisitante = id;
                    }
                }

                // Obtiene las fechas únicamente si están seleccionadas.
                DateTime? fechaDesde = dtpDesde.Checked
                    ? dtpDesde.Value.Date
                    : null;

                DateTime? fechaHasta = dtpHasta.Checked
                    ? dtpHasta.Value.Date
                    : null;

                string estado = cmbEstado.SelectedItem?.ToString() ?? "Todos";

                // Ejecuta la búsqueda mediante la capa lógica.
                List<Ingreso> ingresos = ingresoLogica.BuscarIngresos(
                    txtBuscar.Text,
                    fechaDesde,
                    fechaHasta,
                    idTipoVisitante,
                    estado,
                    usuarioActual);

                dgvIngresos.DataSource = null;
                dgvIngresos.DataSource = ingresos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo consultar el historial.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Ejecuta la búsqueda cuando se presiona el botón Buscar.
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            CargarHistorial();
        }

        // Limpia los filtros y muestra nuevamente todos los ingresos.
        private void btnLimpiarFiltros_Click(object? sender, EventArgs e)
        {
            txtBuscar.Clear();

            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            cmbFiltroTipo.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;

            CargarHistorial();
        }

        // Actualiza el historial de ingresos.
        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            CargarHistorial();
        }

        // Obtiene el ingreso seleccionado en el DataGridView.
        private Ingreso? ObtenerIngresoSeleccionado()
        {
            if (dgvIngresos.CurrentRow == null)
            {
                return null;
            }

            return dgvIngresos.CurrentRow.DataBoundItem as Ingreso;
        }

        // Permite iniciar o guardar la modificación de un ingreso.
        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (!modoEdicion)
            {
                IniciarModificacion();
            }
            else
            {
                GuardarModificacion();
            }
        }

        // Habilita la edición de un registro seleccionado.
        private void IniciarModificacion()
        {
            Ingreso? ingreso = ObtenerIngresoSeleccionado();

            if (ingreso == null)
            {
                MessageBox.Show(
                    "Seleccione un ingreso de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (ingreso.Estado != "Activo")
            {
                MessageBox.Show(
                    "No se pueden modificar ingresos anulados.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Bloquea todas las filas y habilita únicamente la seleccionada.
            dgvIngresos.ReadOnly = false;

            foreach (DataGridViewRow fila in dgvIngresos.Rows)
            {
                fila.ReadOnly = true;
            }

            DataGridViewRow filaSeleccionada = dgvIngresos.CurrentRow;
            filaSeleccionada.ReadOnly = false;

            // Solo permite modificar el tipo, cantidad y método de pago.
            filaSeleccionada.Cells["colTipoVisitante"].ReadOnly = false;
            filaSeleccionada.Cells["colCantidad"].ReadOnly = false;
            filaSeleccionada.Cells["colMetodoPago"].ReadOnly = false;

            modoEdicion = true;

            // Cambia el texto del botón para guardar los cambios.
            btnModificar.Text = "Guardar cambios";

            btnBuscar.Enabled = false;
            btnLimpiarFiltros.Enabled = false;
            btnActualizar.Enabled = false;
            btnAnular.Enabled = false;
            btnEliminar.Enabled = false;

            // Selecciona la primera celda que puede modificarse.
            dgvIngresos.CurrentCell =
                filaSeleccionada.Cells["colTipoVisitante"];

            dgvIngresos.BeginEdit(true);

            MessageBox.Show(
                "Modifique el tipo de visitante, la cantidad o el método de pago.\n" +
                "Después presione Guardar cambios.",
                "Modificación de ingreso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Guarda los cambios realizados en el ingreso seleccionado.
        private void GuardarModificacion()
        {
            try
            {
                // Finaliza la edición de la celda actual.
                dgvIngresos.EndEdit();

                Ingreso? ingreso = ObtenerIngresoSeleccionado();

                if (ingreso == null)
                {
                    throw new InvalidOperationException(
                        "No se pudo obtener el ingreso seleccionado.");
                }

                // Envía los cambios a la capa lógica.
                ingresoLogica.ModificarIngreso(
                    ingreso.IdIngreso,
                    ingreso.IdTipoVisitante,
                    ingreso.CantidadPersonas,
                    ingreso.IdMetodoPago,
                    usuarioActual);

                MessageBox.Show(
                    "El ingreso se modificó correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Finaliza el modo de edición y actualiza la información.
                SalirModoEdicion();
                CargarHistorial();
                CargarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo modificar el ingreso.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SalirModoEdicion();
                CargarHistorial();
            }
        }

        // Restablece el DataGridView después de una modificación.
        private void SalirModoEdicion()
        {
            modoEdicion = false;

            dgvIngresos.ReadOnly = true;

            btnModificar.Text = "Modificar ingreso";

            btnBuscar.Enabled = true;
            btnLimpiarFiltros.Enabled = true;
            btnActualizar.Enabled = true;
            btnAnular.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Anula el ingreso seleccionado conservando su historial.
        private void btnAnular_Click(object? sender, EventArgs e)
        {
            Ingreso? ingreso = ObtenerIngresoSeleccionado();

            if (ingreso == null)
            {
                MessageBox.Show(
                    "Seleccione un ingreso de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (ingreso.Estado != "Activo")
            {
                MessageBox.Show(
                    "El ingreso seleccionado ya está anulado.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Solicita confirmación antes de anular el ingreso.
            DialogResult respuesta = MessageBox.Show(
                "¿Desea anular el ingreso número " +
                ingreso.IdIngreso + "?",
                "Confirmar anulación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Envía la operación a la capa lógica.
                ingresoLogica.AnularIngreso(
                    ingreso.IdIngreso,
                    usuarioActual);

                MessageBox.Show(
                    "El ingreso se anuló correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Actualiza el historial y el resumen.
                CargarHistorial();
                CargarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo anular el ingreso.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Elimina definitivamente un ingreso que ya fue anulado.
        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            Ingreso? ingreso = ObtenerIngresoSeleccionado();

            if (ingreso == null)
            {
                MessageBox.Show(
                    "Seleccione un ingreso de la lista.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (ingreso.Estado != "Anulado")
            {
                MessageBox.Show(
                    "Solo se pueden eliminar ingresos que ya fueron anulados.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Solicita confirmación antes de eliminar definitivamente el ingreso.
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar definitivamente el ingreso número " +
                ingreso.IdIngreso + "? Esta operación no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Envía la operación a la capa lógica.
                ingresoLogica.EliminarIngreso(
                    ingreso.IdIngreso,
                    usuarioActual);

                MessageBox.Show(
                    "El ingreso se eliminó correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Actualiza el historial y el resumen.
                CargarHistorial();
                CargarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el ingreso.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Consulta y muestra el resumen general de ingresos.
        private void CargarResumen()
        {
            try
            {
                DateTime? fechaDesde = dtpResumenDesde.Checked
                    ? dtpResumenDesde.Value.Date
                    : null;

                DateTime? fechaHasta = dtpResumenHasta.Checked
                    ? dtpResumenHasta.Value.Date
                    : null;

                // Obtiene los resultados calculados en SQL Server.
                ResumenIngresos resumen = ingresoLogica.ObtenerResumen(
                    fechaDesde,
                    fechaHasta,
                    usuarioActual);

                // Muestra los indicadores generales.
                lblTotalIngresosValor.Text =
                    resumen.TotalIngresos.ToString();

                lblTotalPersonasValor.Text =
                    resumen.TotalPersonas.ToString();

                lblTotalRecaudadoValor.Text =
                    "₡" + resumen.MontoRecaudado.ToString("N2");

                // Muestra el resumen agrupado por tipo de visitante.
                dgvResumenTipos.DataSource = null;
                dgvResumenTipos.DataSource = resumen.VisitantesPorTipo;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo obtener el resumen de ingresos.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Actualiza el resumen cuando se presiona el botón correspondiente.
        private void btnConsultarResumen_Click(object? sender, EventArgs e)
        {
            CargarResumen();
        }

        // Cierra el formulario de historial y consultas.
        private void btnCerrar_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}