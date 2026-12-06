namespace ControlVisitantes.Formularios
{
    partial class FrmUsuarios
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
            dgvUsuarios = new DataGridView();
            btnActualizar = new Button();
            btnActivar = new Button();
            btnDesactivar = new Button();
            grpRegistrarUsuario = new GroupBox();
            btnCrearUsuario = new Button();
            txtConfirmarContrasena = new TextBox();
            lblConfirmarContrasena = new Label();
            txtContrasena = new TextBox();
            lblContrasena = new Label();
            txtNombreUsuario = new TextBox();
            lblNombreUsuario = new Label();
            txtNombreCompleto = new TextBox();
            lblNombreCompleto = new Label();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            grpRegistrarUsuario.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(228, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(254, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Administración de usuarios";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(56, 84);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new Size(658, 206);
            dgvUsuarios.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(56, 316);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(117, 23);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnActivar
            // 
            btnActivar.Location = new Point(179, 316);
            btnActivar.Name = "btnActivar";
            btnActivar.Size = new Size(117, 23);
            btnActivar.TabIndex = 3;
            btnActivar.Text = "Activar cuenta";
            btnActivar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Location = new Point(302, 316);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(117, 23);
            btnDesactivar.TabIndex = 4;
            btnDesactivar.Text = "Desactivar cuenta";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // grpRegistrarUsuario
            // 
            grpRegistrarUsuario.Controls.Add(btnCrearUsuario);
            grpRegistrarUsuario.Controls.Add(txtConfirmarContrasena);
            grpRegistrarUsuario.Controls.Add(lblConfirmarContrasena);
            grpRegistrarUsuario.Controls.Add(txtContrasena);
            grpRegistrarUsuario.Controls.Add(lblContrasena);
            grpRegistrarUsuario.Controls.Add(txtNombreUsuario);
            grpRegistrarUsuario.Controls.Add(lblNombreUsuario);
            grpRegistrarUsuario.Controls.Add(txtNombreCompleto);
            grpRegistrarUsuario.Controls.Add(lblNombreCompleto);
            grpRegistrarUsuario.Location = new Point(56, 380);
            grpRegistrarUsuario.Name = "grpRegistrarUsuario";
            grpRegistrarUsuario.Size = new Size(660, 269);
            grpRegistrarUsuario.TabIndex = 5;
            grpRegistrarUsuario.TabStop = false;
            grpRegistrarUsuario.Text = "Registrar nuevo usuario";
            // 
            // btnCrearUsuario
            // 
            btnCrearUsuario.BackColor = Color.MediumSeaGreen;
            btnCrearUsuario.Location = new Point(561, 240);
            btnCrearUsuario.Name = "btnCrearUsuario";
            btnCrearUsuario.Size = new Size(93, 23);
            btnCrearUsuario.TabIndex = 8;
            btnCrearUsuario.Text = "Crear usuario";
            btnCrearUsuario.UseVisualStyleBackColor = false;
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.Location = new Point(199, 138);
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.Size = new Size(155, 23);
            txtConfirmarContrasena.TabIndex = 7;
            txtConfirmarContrasena.UseSystemPasswordChar = true;
            // 
            // lblConfirmarContrasena
            // 
            lblConfirmarContrasena.AutoSize = true;
            lblConfirmarContrasena.Location = new Point(199, 109);
            lblConfirmarContrasena.Name = "lblConfirmarContrasena";
            lblConfirmarContrasena.Size = new Size(122, 15);
            lblConfirmarContrasena.TabIndex = 6;
            lblConfirmarContrasena.Text = "Confirmar contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(18, 138);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(155, 23);
            txtContrasena.TabIndex = 5;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(18, 109);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(67, 15);
            lblContrasena.TabIndex = 4;
            lblContrasena.Text = "Contraseña";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(199, 51);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(155, 23);
            txtNombreUsuario.TabIndex = 3;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(199, 33);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(109, 15);
            lblNombreUsuario.TabIndex = 2;
            lblNombreUsuario.Text = "Nombre de usuario";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(17, 51);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(156, 23);
            txtNombreCompleto.TabIndex = 1;
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(18, 33);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(105, 15);
            lblNombreCompleto.TabIndex = 0;
            lblNombreCompleto.Text = "Nombre completo";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(425, 316);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 6;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 661);
            Controls.Add(btnCerrar);
            Controls.Add(grpRegistrarUsuario);
            Controls.Add(btnDesactivar);
            Controls.Add(btnActivar);
            Controls.Add(btnActualizar);
            Controls.Add(dgvUsuarios);
            Controls.Add(lblTitulo);
            Name = "FrmUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmUsuarios";
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            grpRegistrarUsuario.ResumeLayout(false);
            grpRegistrarUsuario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvUsuarios;
        private Button btnActualizar;
        private Button btnActivar;
        private Button btnDesactivar;
        private GroupBox grpRegistrarUsuario;
        private TextBox txtNombreCompleto;
        private Label lblNombreCompleto;
        private Button btnCrearUsuario;
        private TextBox txtConfirmarContrasena;
        private Label lblConfirmarContrasena;
        private TextBox txtContrasena;
        private Label lblContrasena;
        private TextBox txtNombreUsuario;
        private Label lblNombreUsuario;
        private Button btnCerrar;
    }
}