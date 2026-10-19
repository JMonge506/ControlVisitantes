namespace ControlVisitantes
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblTipoVisitante = new Label();
            cmbTipoVisitante = new ComboBox();
            lblCantidadPersonas = new Label();
            nudCantidad = new NumericUpDown();
            lblMetodoPago = new Label();
            cmbMetodoPago = new ComboBox();
            lblTarifa = new Label();
            lblMontoTotal = new Label();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(240, 25);
            label1.TabIndex = 0;
            label1.Text = "CONTROL DE VISITANTES";
            // 
            // lblTipoVisitante
            // 
            lblTipoVisitante.AutoSize = true;
            lblTipoVisitante.Location = new Point(33, 70);
            lblTipoVisitante.Name = "lblTipoVisitante";
            lblTipoVisitante.Size = new Size(97, 15);
            lblTipoVisitante.TabIndex = 1;
            lblTipoVisitante.Text = "Tipo de visitante:";
            lblTipoVisitante.Click += label2_Click;
            // 
            // cmbTipoVisitante
            // 
            cmbTipoVisitante.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoVisitante.FormattingEnabled = true;
            cmbTipoVisitante.Items.AddRange(new object[] { "Nacional", "Extranjero" });
            cmbTipoVisitante.Location = new Point(33, 88);
            cmbTipoVisitante.Name = "cmbTipoVisitante";
            cmbTipoVisitante.Size = new Size(121, 23);
            cmbTipoVisitante.TabIndex = 2;
            cmbTipoVisitante.SelectedIndexChanged += cmbTipoVisitante_SelectedIndexChanged;
            // 
            // lblCantidadPersonas
            // 
            lblCantidadPersonas.AutoSize = true;
            lblCantidadPersonas.Location = new Point(33, 125);
            lblCantidadPersonas.Name = "lblCantidadPersonas";
            lblCantidadPersonas.Size = new Size(124, 15);
            lblCantidadPersonas.TabIndex = 3;
            lblCantidadPersonas.Text = "Cantidad de personas:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(33, 143);
            nudCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(120, 23);
            nudCantidad.TabIndex = 4;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // lblMetodoPago
            // 
            lblMetodoPago.AutoSize = true;
            lblMetodoPago.Location = new Point(33, 182);
            lblMetodoPago.Name = "lblMetodoPago";
            lblMetodoPago.Size = new Size(98, 15);
            lblMetodoPago.TabIndex = 5;
            lblMetodoPago.Text = "Método de pago:";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.FormattingEnabled = true;
            cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "SINPE Móvil" });
            cmbMetodoPago.Location = new Point(33, 200);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(121, 23);
            cmbMetodoPago.TabIndex = 6;
            // 
            // lblTarifa
            // 
            lblTarifa.AutoSize = true;
            lblTarifa.Location = new Point(33, 252);
            lblTarifa.Name = "lblTarifa";
            lblTarifa.Size = new Size(120, 15);
            lblTarifa.TabIndex = 7;
            lblTarifa.Text = "Tarifa por persona: ₡0";
            // 
            // lblMontoTotal
            // 
            lblMontoTotal.AutoSize = true;
            lblMontoTotal.Location = new Point(33, 280);
            lblMontoTotal.Name = "lblMontoTotal";
            lblMontoTotal.Size = new Size(88, 15);
            lblMontoTotal.TabIndex = 8;
            lblMontoTotal.Text = "Monto total: ₡0";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(33, 333);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 33);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrar ingreso";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(154, 333);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(115, 33);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(275, 333);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(115, 33);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblMontoTotal);
            Controls.Add(lblTarifa);
            Controls.Add(cmbMetodoPago);
            Controls.Add(lblMetodoPago);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidadPersonas);
            Controls.Add(cmbTipoVisitante);
            Controls.Add(lblTipoVisitante);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Sistema de Control de Visitantes";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblTipoVisitante;
        private ComboBox cmbTipoVisitante;
        private Label lblCantidadPersonas;
        private NumericUpDown nudCantidad;
        private Label lblMetodoPago;
        private ComboBox cmbMetodoPago;
        private Label lblTarifa;
        private Label lblMontoTotal;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
