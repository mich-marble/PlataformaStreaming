namespace ClienteStreaming
{
    partial class AdminForm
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
            lblBienvenida = new Label();
            btnCerrarSesion = new Button();
            grpSubir = new GroupBox();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblCategoria = new Label();
            txtCategoria = new TextBox();
            btnSeleccionarArchivo = new Button();
            lblArchivoSeleccionado = new Label();
            btnSubir = new Button();
            grpCatalogo = new GroupBox();
            dgvCatalogo = new DataGridView();
            btnActualizar = new Button();
            btnEliminar = new Button();
            openFileDialogContenido = new OpenFileDialog();
            grpSubir.SuspendLayout();
            grpCatalogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).BeginInit();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBienvenida.Location = new Point(20, 16);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(190, 21);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Panel de Administrador";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.Location = new Point(745, 12);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(135, 32);
            btnCerrarSesion.TabIndex = 1;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // grpSubir
            // 
            grpSubir.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSubir.Controls.Add(btnSubir);
            grpSubir.Controls.Add(lblArchivoSeleccionado);
            grpSubir.Controls.Add(btnSeleccionarArchivo);
            grpSubir.Controls.Add(txtCategoria);
            grpSubir.Controls.Add(lblCategoria);
            grpSubir.Controls.Add(cmbTipo);
            grpSubir.Controls.Add(lblTipo);
            grpSubir.Controls.Add(txtTitulo);
            grpSubir.Controls.Add(lblTitulo);
            grpSubir.Location = new Point(20, 56);
            grpSubir.Name = "grpSubir";
            grpSubir.Size = new Size(860, 145);
            grpSubir.TabIndex = 2;
            grpSubir.TabStop = false;
            grpSubir.Text = "Publicar nuevo contenido (SOAP)";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(16, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(47, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(72, 27);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(250, 27);
            txtTitulo.TabIndex = 1;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(345, 30);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(39, 20);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Musica", "Pelicula" });
            cmbTipo.Location = new Point(392, 27);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(140, 28);
            cmbTipo.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(555, 30);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(73, 20);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría:";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(636, 27);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(205, 27);
            txtCategoria.TabIndex = 5;
            txtCategoria.Text = "General";
            // 
            // btnSeleccionarArchivo
            // 
            btnSeleccionarArchivo.Location = new Point(16, 76);
            btnSeleccionarArchivo.Name = "btnSeleccionarArchivo";
            btnSeleccionarArchivo.Size = new Size(175, 34);
            btnSeleccionarArchivo.TabIndex = 6;
            btnSeleccionarArchivo.Text = "Seleccionar archivo...";
            btnSeleccionarArchivo.UseVisualStyleBackColor = true;
            btnSeleccionarArchivo.Click += btnSeleccionarArchivo_Click;
            // 
            // lblArchivoSeleccionado
            // 
            lblArchivoSeleccionado.AutoEllipsis = true;
            lblArchivoSeleccionado.ForeColor = Color.DimGray;
            lblArchivoSeleccionado.Location = new Point(205, 83);
            lblArchivoSeleccionado.Name = "lblArchivoSeleccionado";
            lblArchivoSeleccionado.Size = new Size(445, 22);
            lblArchivoSeleccionado.TabIndex = 7;
            lblArchivoSeleccionado.Text = "Ningún archivo seleccionado";
            // 
            // btnSubir
            // 
            btnSubir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSubir.Location = new Point(666, 76);
            btnSubir.Name = "btnSubir";
            btnSubir.Size = new Size(175, 34);
            btnSubir.TabIndex = 8;
            btnSubir.Text = "Subir contenido";
            btnSubir.UseVisualStyleBackColor = true;
            btnSubir.Click += btnSubir_Click;
            // 
            // grpCatalogo
            // 
            grpCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpCatalogo.Controls.Add(btnEliminar);
            grpCatalogo.Controls.Add(btnActualizar);
            grpCatalogo.Controls.Add(dgvCatalogo);
            grpCatalogo.Location = new Point(20, 215);
            grpCatalogo.Name = "grpCatalogo";
            grpCatalogo.Size = new Size(860, 315);
            grpCatalogo.TabIndex = 3;
            grpCatalogo.TabStop = false;
            grpCatalogo.Text = "Catálogo publicado en el servidor";
            // 
            // dgvCatalogo
            // 
            dgvCatalogo.AllowUserToAddRows = false;
            dgvCatalogo.AllowUserToDeleteRows = false;
            dgvCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCatalogo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCatalogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalogo.Location = new Point(16, 28);
            dgvCatalogo.MultiSelect = false;
            dgvCatalogo.Name = "dgvCatalogo";
            dgvCatalogo.ReadOnly = true;
            dgvCatalogo.RowHeadersVisible = false;
            dgvCatalogo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalogo.Size = new Size(825, 225);
            dgvCatalogo.TabIndex = 0;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnActualizar.Location = new Point(16, 266);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(165, 34);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar catálogo";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEliminar.Location = new Point(666, 266);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(175, 34);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar seleccionado";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // openFileDialogContenido
            // 
            openFileDialogContenido.Filter = "Multimedia|*.mp3;*.m4a;*.wav;*.ogg;*.mp4;*.mkv;*.avi;*.webm|Todos los archivos|*.*";
            openFileDialogContenido.Title = "Seleccionar archivo multimedia";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(grpCatalogo);
            Controls.Add(grpSubir);
            Controls.Add(btnCerrarSesion);
            Controls.Add(lblBienvenida);
            MinimumSize = new Size(820, 520);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrador - Plataforma Streaming";
            Load += AdminForm_Load;
            grpSubir.ResumeLayout(false);
            grpSubir.PerformLayout();
            grpCatalogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Button btnCerrarSesion;
        private GroupBox grpSubir;
        private Label lblTitulo;
        private TextBox txtTitulo;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblCategoria;
        private TextBox txtCategoria;
        private Button btnSeleccionarArchivo;
        private Label lblArchivoSeleccionado;
        private Button btnSubir;
        private GroupBox grpCatalogo;
        private DataGridView dgvCatalogo;
        private Button btnActualizar;
        private Button btnEliminar;
        private OpenFileDialog openFileDialogContenido;
    }
}
