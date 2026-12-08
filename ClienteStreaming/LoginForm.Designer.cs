namespace ClienteStreaming
{
    partial class LoginForm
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
            lblTituloApp = new Label();
            lblModo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            btnIniciarSesion = new Button();
            btnCrearCuenta = new Button();
            SuspendLayout();
            // 
            // lblTituloApp
            // 
            lblTituloApp.AutoSize = true;
            lblTituloApp.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTituloApp.Location = new Point(45, 31);
            lblTituloApp.Name = "lblTituloApp";
            lblTituloApp.Size = new Size(300, 37);
            lblTituloApp.TabIndex = 0;
            lblTituloApp.Text = "Plataforma Streaming";
            // 
            // lblModo
            // 
            lblModo.AutoSize = true;
            lblModo.Font = new Font("Segoe UI", 11F);
            lblModo.ForeColor = Color.DimGray;
            lblModo.Location = new Point(45, 68);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(122, 25);
            lblModo.TabIndex = 1;
            lblModo.Text = "Iniciar sesión";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(45, 108);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(62, 20);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(45, 131);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(365, 27);
            txtUsuario.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(45, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(86, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Contraseña:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(45, 193);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(365, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(45, 232);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(135, 20);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre completo:";
            lblNombre.Visible = false;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(45, 255);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(365, 27);
            txtNombre.TabIndex = 7;
            txtNombre.Visible = false;
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.Location = new Point(45, 240);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(175, 36);
            btnIniciarSesion.TabIndex = 8;
            btnIniciarSesion.Text = "Iniciar sesión";
            btnIniciarSesion.UseVisualStyleBackColor = true;
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            // 
            // btnCrearCuenta
            // 
            btnCrearCuenta.Location = new Point(235, 240);
            btnCrearCuenta.Name = "btnCrearCuenta";
            btnCrearCuenta.Size = new Size(175, 36);
            btnCrearCuenta.TabIndex = 9;
            btnCrearCuenta.Text = "Crear cuenta";
            btnCrearCuenta.UseVisualStyleBackColor = true;
            btnCrearCuenta.Click += btnCrearCuenta_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnIniciarSesion;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 310);
            Controls.Add(btnCrearCuenta);
            Controls.Add(btnIniciarSesion);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblModo);
            Controls.Add(lblTituloApp);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Plataforma Streaming";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloApp;
        private Label lblModo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnIniciarSesion;
        private Button btnCrearCuenta;
    }
}
