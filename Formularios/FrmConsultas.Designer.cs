namespace ControlVisitantes.Formularios
{
    partial class FrmConsultas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabConsultas = new TabControl();
            tabHistorial = new TabPage();
            btnCerrar = new Button();
            btnAnular = new Button();
            btnModificar = new Button();
            btnActualizar = new Button();
            dgvIngresos = new DataGridView();
            cmbEstado = new ComboBox();
            lblEstado = new Label();
            btnLimpiarFiltros = new Button();
            btnBuscar = new Button();
            cmbFiltroTipo = new ComboBox();
            lblTipoFiltro = new Label();
            dtpHasta = new DateTimePicker();
            lblFechaHasta = new Label();
            dtpDesde = new DateTimePicker();
            lblFechaDesde = new Label();
            txtBuscar = new TextBox();
            lblBuscar = new Label();
            tabResumen = new TabPage();
            grpResumenTipos = new GroupBox();
            dgvResumenTipos = new DataGridView();
            grpResumenGeneral = new GroupBox();
            lblTotalRecaudadoValor = new Label();
            lblTotalRecaudado = new Label();
            lblTotalPersonasValor = new Label();
            lblTotalPersonas = new Label();
            lblTotalIngresosValor = new Label();
            lblTotalIngresos = new Label();
            btnConsultarResumen = new Button();
            dtpResumenHasta = new DateTimePicker();
            lblResumenHasta = new Label();
            dtpResumenDesde = new DateTimePicker();
            lblResumenDesde = new Label();
            btnEliminar = new Button();
            tabConsultas.SuspendLayout();
            tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
            tabResumen.SuspendLayout();
            grpResumenTipos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResumenTipos).BeginInit();
            grpResumenGeneral.SuspendLayout();
            SuspendLayout();
            // 
            // tabConsultas
            // 
            tabConsultas.Controls.Add(tabHistorial);
            tabConsultas.Controls.Add(tabResumen);
            tabConsultas.Location = new Point(4, 6);
            tabConsultas.Name = "tabConsultas";
            tabConsultas.SelectedIndex = 0;
            tabConsultas.Size = new Size(1078, 589);
            tabConsultas.TabIndex = 0;
            // 
            // tabHistorial
            // 
            tabHistorial.Controls.Add(btnEliminar);
            tabHistorial.Controls.Add(btnCerrar);
            tabHistorial.Controls.Add(btnAnular);
            tabHistorial.Controls.Add(btnModificar);
            tabHistorial.Controls.Add(btnActualizar);
            tabHistorial.Controls.Add(dgvIngresos);
            tabHistorial.Controls.Add(cmbEstado);
            tabHistorial.Controls.Add(lblEstado);
            tabHistorial.Controls.Add(btnLimpiarFiltros);
            tabHistorial.Controls.Add(btnBuscar);
            tabHistorial.Controls.Add(cmbFiltroTipo);
            tabHistorial.Controls.Add(lblTipoFiltro);
            tabHistorial.Controls.Add(dtpHasta);
            tabHistorial.Controls.Add(lblFechaHasta);
            tabHistorial.Controls.Add(dtpDesde);
            tabHistorial.Controls.Add(lblFechaDesde);
            tabHistorial.Controls.Add(txtBuscar);
            tabHistorial.Controls.Add(lblBuscar);
            tabHistorial.Location = new Point(4, 24);
            tabHistorial.Name = "tabHistorial";
            tabHistorial.Padding = new Padding(3);
            tabHistorial.Size = new Size(1070, 561);
            tabHistorial.TabIndex = 0;
            tabHistorial.Text = "Historial de ingresos";
            tabHistorial.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(989, 532);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 16;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnAnular
            // 
            btnAnular.Location = new Point(241, 500);
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new Size(119, 23);
            btnAnular.TabIndex = 15;
            btnAnular.Text = "Anular ingreso";
            btnAnular.UseVisualStyleBackColor = true;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(116, 500);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(119, 23);
            btnModificar.TabIndex = 14;
            btnModificar.Text = "Modificar ingreso";
            btnModificar.UseVisualStyleBackColor = true;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(35, 500);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // dgvIngresos
            // 
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngresos.Location = new Point(35, 245);
            dgvIngresos.MultiSelect = false;
            dgvIngresos.Name = "dgvIngresos";
            dgvIngresos.ReadOnly = true;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.Size = new Size(899, 249);
            dgvIngresos.TabIndex = 12;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(32, 175);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 11;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(36, 147);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(42, 15);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Estado";
            // 
            // btnLimpiarFiltros
            // 
            btnLimpiarFiltros.Location = new Point(35, 216);
            btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            btnLimpiarFiltros.Size = new Size(119, 23);
            btnLimpiarFiltros.TabIndex = 9;
            btnLimpiarFiltros.Text = "Limpiar filtros";
            btnLimpiarFiltros.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(160, 216);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // cmbFiltroTipo
            // 
            cmbFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroTipo.FormattingEnabled = true;
            cmbFiltroTipo.Location = new Point(331, 49);
            cmbFiltroTipo.Name = "cmbFiltroTipo";
            cmbFiltroTipo.Size = new Size(121, 23);
            cmbFiltroTipo.TabIndex = 7;
            // 
            // lblTipoFiltro
            // 
            lblTipoFiltro.AutoSize = true;
            lblTipoFiltro.Location = new Point(331, 22);
            lblTipoFiltro.Name = "lblTipoFiltro";
            lblTipoFiltro.Size = new Size(94, 15);
            lblTipoFiltro.TabIndex = 6;
            lblTipoFiltro.Text = "Tipo de visitante";
            // 
            // dtpHasta
            // 
            dtpHasta.Checked = false;
            dtpHasta.Location = new Point(331, 110);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Size = new Size(234, 23);
            dtpHasta.TabIndex = 5;
            // 
            // lblFechaHasta
            // 
            lblFechaHasta.AutoSize = true;
            lblFechaHasta.Location = new Point(331, 92);
            lblFechaHasta.Name = "lblFechaHasta";
            lblFechaHasta.Size = new Size(69, 15);
            lblFechaHasta.TabIndex = 4;
            lblFechaHasta.Text = "Fecha hasta";
            // 
            // dtpDesde
            // 
            dtpDesde.Checked = false;
            dtpDesde.Location = new Point(32, 110);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Size = new Size(234, 23);
            dtpDesde.TabIndex = 3;
            // 
            // lblFechaDesde
            // 
            lblFechaDesde.AutoSize = true;
            lblFechaDesde.Location = new Point(32, 92);
            lblFechaDesde.Name = "lblFechaDesde";
            lblFechaDesde.Size = new Size(72, 15);
            lblFechaDesde.TabIndex = 2;
            lblFechaDesde.Text = "Fecha desde";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(32, 50);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(216, 23);
            txtBuscar.TabIndex = 1;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(32, 23);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(42, 15);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar";
            // 
            // tabResumen
            // 
            tabResumen.Controls.Add(grpResumenTipos);
            tabResumen.Controls.Add(grpResumenGeneral);
            tabResumen.Controls.Add(btnConsultarResumen);
            tabResumen.Controls.Add(dtpResumenHasta);
            tabResumen.Controls.Add(lblResumenHasta);
            tabResumen.Controls.Add(dtpResumenDesde);
            tabResumen.Controls.Add(lblResumenDesde);
            tabResumen.Location = new Point(4, 24);
            tabResumen.Name = "tabResumen";
            tabResumen.Padding = new Padding(3);
            tabResumen.Size = new Size(1070, 561);
            tabResumen.TabIndex = 1;
            tabResumen.Text = "Resumen de ingresos";
            tabResumen.UseVisualStyleBackColor = true;
            // 
            // grpResumenTipos
            // 
            grpResumenTipos.Controls.Add(dgvResumenTipos);
            grpResumenTipos.Location = new Point(22, 233);
            grpResumenTipos.Name = "grpResumenTipos";
            grpResumenTipos.Size = new Size(970, 260);
            grpResumenTipos.TabIndex = 6;
            grpResumenTipos.TabStop = false;
            grpResumenTipos.Text = "Visitantes por tipo";
            // 
            // dgvResumenTipos
            // 
            dgvResumenTipos.AllowUserToAddRows = false;
            dgvResumenTipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResumenTipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResumenTipos.Location = new Point(6, 22);
            dgvResumenTipos.MultiSelect = false;
            dgvResumenTipos.Name = "dgvResumenTipos";
            dgvResumenTipos.ReadOnly = true;
            dgvResumenTipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResumenTipos.Size = new Size(958, 232);
            dgvResumenTipos.TabIndex = 0;
            // 
            // grpResumenGeneral
            // 
            grpResumenGeneral.Controls.Add(lblTotalRecaudadoValor);
            grpResumenGeneral.Controls.Add(lblTotalRecaudado);
            grpResumenGeneral.Controls.Add(lblTotalPersonasValor);
            grpResumenGeneral.Controls.Add(lblTotalPersonas);
            grpResumenGeneral.Controls.Add(lblTotalIngresosValor);
            grpResumenGeneral.Controls.Add(lblTotalIngresos);
            grpResumenGeneral.Location = new Point(22, 103);
            grpResumenGeneral.Name = "grpResumenGeneral";
            grpResumenGeneral.Size = new Size(970, 110);
            grpResumenGeneral.TabIndex = 5;
            grpResumenGeneral.TabStop = false;
            grpResumenGeneral.Text = "Resumen general";
            // 
            // lblTotalRecaudadoValor
            // 
            lblTotalRecaudadoValor.AutoSize = true;
            lblTotalRecaudadoValor.Location = new Point(532, 60);
            lblTotalRecaudadoValor.Name = "lblTotalRecaudadoValor";
            lblTotalRecaudadoValor.Size = new Size(19, 15);
            lblTotalRecaudadoValor.TabIndex = 5;
            lblTotalRecaudadoValor.Text = "₡0";
            // 
            // lblTotalRecaudado
            // 
            lblTotalRecaudado.AutoSize = true;
            lblTotalRecaudado.Location = new Point(529, 35);
            lblTotalRecaudado.Name = "lblTotalRecaudado";
            lblTotalRecaudado.Size = new Size(102, 15);
            lblTotalRecaudado.TabIndex = 4;
            lblTotalRecaudado.Text = "Monto recaudado";
            // 
            // lblTotalPersonasValor
            // 
            lblTotalPersonasValor.AutoSize = true;
            lblTotalPersonasValor.Location = new Point(291, 60);
            lblTotalPersonasValor.Name = "lblTotalPersonasValor";
            lblTotalPersonasValor.Size = new Size(13, 15);
            lblTotalPersonasValor.TabIndex = 3;
            lblTotalPersonasValor.Text = "0";
            // 
            // lblTotalPersonas
            // 
            lblTotalPersonas.AutoSize = true;
            lblTotalPersonas.Location = new Point(288, 35);
            lblTotalPersonas.Name = "lblTotalPersonas";
            lblTotalPersonas.Size = new Size(101, 15);
            lblTotalPersonas.TabIndex = 2;
            lblTotalPersonas.Text = "Total de visitantes";
            // 
            // lblTotalIngresosValor
            // 
            lblTotalIngresosValor.AutoSize = true;
            lblTotalIngresosValor.Location = new Point(19, 66);
            lblTotalIngresosValor.Name = "lblTotalIngresosValor";
            lblTotalIngresosValor.Size = new Size(13, 15);
            lblTotalIngresosValor.TabIndex = 1;
            lblTotalIngresosValor.Text = "0";
            // 
            // lblTotalIngresos
            // 
            lblTotalIngresos.AutoSize = true;
            lblTotalIngresos.Location = new Point(16, 35);
            lblTotalIngresos.Name = "lblTotalIngresos";
            lblTotalIngresos.Size = new Size(96, 15);
            lblTotalIngresos.TabIndex = 0;
            lblTotalIngresos.Text = "Total de ingresos";
            // 
            // btnConsultarResumen
            // 
            btnConsultarResumen.Location = new Point(553, 50);
            btnConsultarResumen.Name = "btnConsultarResumen";
            btnConsultarResumen.Size = new Size(129, 23);
            btnConsultarResumen.TabIndex = 4;
            btnConsultarResumen.Text = "Consultar resumen";
            btnConsultarResumen.UseVisualStyleBackColor = true;
            // 
            // dtpResumenHasta
            // 
            dtpResumenHasta.Checked = false;
            dtpResumenHasta.Location = new Point(282, 50);
            dtpResumenHasta.Name = "dtpResumenHasta";
            dtpResumenHasta.ShowCheckBox = true;
            dtpResumenHasta.Size = new Size(239, 23);
            dtpResumenHasta.TabIndex = 3;
            // 
            // lblResumenHasta
            // 
            lblResumenHasta.AutoSize = true;
            lblResumenHasta.Location = new Point(282, 21);
            lblResumenHasta.Name = "lblResumenHasta";
            lblResumenHasta.Size = new Size(69, 15);
            lblResumenHasta.TabIndex = 2;
            lblResumenHasta.Text = "Fecha hasta";
            // 
            // dtpResumenDesde
            // 
            dtpResumenDesde.Checked = false;
            dtpResumenDesde.Location = new Point(22, 50);
            dtpResumenDesde.Name = "dtpResumenDesde";
            dtpResumenDesde.ShowCheckBox = true;
            dtpResumenDesde.Size = new Size(239, 23);
            dtpResumenDesde.TabIndex = 1;
            // 
            // lblResumenDesde
            // 
            lblResumenDesde.AutoSize = true;
            lblResumenDesde.Location = new Point(22, 21);
            lblResumenDesde.Name = "lblResumenDesde";
            lblResumenDesde.Size = new Size(72, 15);
            lblResumenDesde.TabIndex = 0;
            lblResumenDesde.Text = "Fecha desde";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(366, 500);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(119, 23);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar ingreso";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // FrmConsultas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 599);
            Controls.Add(tabConsultas);
            Name = "FrmConsultas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial y consultas de ingresos";
            tabConsultas.ResumeLayout(false);
            tabHistorial.ResumeLayout(false);
            tabHistorial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
            tabResumen.ResumeLayout(false);
            tabResumen.PerformLayout();
            grpResumenTipos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResumenTipos).EndInit();
            grpResumenGeneral.ResumeLayout(false);
            grpResumenGeneral.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabConsultas;
        private TabPage tabHistorial;
        private TabPage tabResumen;
        private DateTimePicker dtpDesde;
        private Label lblFechaDesde;
        private TextBox txtBuscar;
        private Label lblBuscar;
        private ComboBox cmbEstado;
        private Label lblEstado;
        private Button btnLimpiarFiltros;
        private Button btnBuscar;
        private ComboBox cmbFiltroTipo;
        private Label lblTipoFiltro;
        private DateTimePicker dtpHasta;
        private Label lblFechaHasta;
        private Button btnCerrar;
        private Button btnAnular;
        private Button btnModificar;
        private Button btnActualizar;
        private DataGridView dgvIngresos;
        private GroupBox grpResumenGeneral;
        private Button btnConsultarResumen;
        private DateTimePicker dtpResumenHasta;
        private Label lblResumenHasta;
        private DateTimePicker dtpResumenDesde;
        private Label lblResumenDesde;
        private GroupBox grpResumenTipos;
        private DataGridView dgvResumenTipos;
        private Label lblTotalRecaudadoValor;
        private Label lblTotalRecaudado;
        private Label lblTotalPersonasValor;
        private Label lblTotalPersonas;
        private Label lblTotalIngresosValor;
        private Label lblTotalIngresos;
        private Button btnEliminar;
    }
}