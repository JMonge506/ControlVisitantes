namespace ControlVisitantes.Formularios
{
    partial class FrmPrincipal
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
            lblTitulo = new Label();
            lblBienvenida = new Label();
            lblUsuario = new Label();
            btnCerrarSesion = new Button();
            btnUsuarios = new Button();
            btnIngresos = new Button();
            btnConsultas = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ImageAlign = ContentAlignment.TopLeft;
            lblTitulo.Location = new Point(328, 29);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(182, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "ControlVisitantes";
            lblTitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBienvenida.ImageAlign = ContentAlignment.TopLeft;
            lblBienvenida.Location = new Point(312, 485);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(77, 17);
            lblBienvenida.TabIndex = 1;
            lblBienvenida.Text = "Bienvenido";
            lblBienvenida.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblUsuario.ImageAlign = ContentAlignment.TopLeft;
            lblUsuario.Location = new Point(409, 485);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(55, 17);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            lblUsuario.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(778, 471);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(94, 28);
            btnCerrarSesion.TabIndex = 3;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            // 
            // btnUsuarios
            // 
            btnUsuarios.Location = new Point(344, 167);
            btnUsuarios.Name = "btnUsuarios";
            btnUsuarios.Size = new Size(140, 23);
            btnUsuarios.TabIndex = 4;
            btnUsuarios.Text = "Administrar usuarios";
            btnUsuarios.UseVisualStyleBackColor = true;
            // 
            // btnIngresos
            // 
            btnIngresos.Location = new Point(344, 124);
            btnIngresos.Name = "btnIngresos";
            btnIngresos.Size = new Size(140, 23);
            btnIngresos.TabIndex = 5;
            btnIngresos.Text = "Registrar ingresos";
            btnIngresos.UseVisualStyleBackColor = true;
            // 
            // btnConsultas
            // 
            btnConsultas.Location = new Point(344, 208);
            btnConsultas.Name = "btnConsultas";
            btnConsultas.Size = new Size(140, 23);
            btnConsultas.TabIndex = 6;
            btnConsultas.Text = "Historial y resumen";
            btnConsultas.UseVisualStyleBackColor = true;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 511);
            Controls.Add(btnConsultas);
            Controls.Add(btnIngresos);
            Controls.Add(btnUsuarios);
            Controls.Add(btnCerrarSesion);
            Controls.Add(lblUsuario);
            Controls.Add(lblBienvenida);
            Controls.Add(lblTitulo);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ControlVisitantes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBienvenida;
        private Label lblUsuario;
        private Button btnCerrarSesion;
        private Button btnUsuarios;
        private Button btnIngresos;
        private Button btnConsultas;
    }
}