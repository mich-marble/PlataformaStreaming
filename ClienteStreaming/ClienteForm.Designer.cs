namespace ClienteStreaming
{
    partial class ClienteForm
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
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            btnActualizar = new Button();
            lblCatalogo = new Label();
            dgvCatalogo = new DataGridView();
            btnAgregarFav = new Button();
            btnReproducir = new Button();
            lblFavoritos = new Label();
            lstFavoritos = new ListBox();
            btnQuitarFav = new Button();
            lblReproductor = new Label();
            pnlVideo = new Panel();
            tbTiempo = new TrackBar();
            lblTiempo = new Label();
            pbStreaming = new ProgressBar();
            btnPlayPausa = new Button();
            lblVolumen = new Label();
            tbVolumen = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tbVolumen).BeginInit();
            SuspendLayout();
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBienvenida.Location = new Point(20, 16);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(135, 21);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Hola, Usuario";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarSesion.Location = new Point(965, 12);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(135, 32);
            btnCerrarSesion.TabIndex = 1;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(20, 62);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(39, 20);
            lblTipo.TabIndex = 2;
            lblTipo.Text = "Tipo:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(62, 59);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(108, 28);
            cmbTipo.TabIndex = 3;
            cmbTipo.SelectedIndexChanged += Filtros_Changed;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(180, 62);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(73, 20);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(258, 59);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(140, 28);
            cmbCategoria.TabIndex = 5;
            cmbCategoria.SelectedIndexChanged += Filtros_Changed;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(408, 56);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(112, 32);
            btnActualizar.TabIndex = 6;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // lblCatalogo
            // 
            lblCatalogo.AutoSize = true;
            lblCatalogo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCatalogo.Location = new Point(20, 100);
            lblCatalogo.Name = "lblCatalogo";
            lblCatalogo.Size = new Size(140, 19);
            lblCatalogo.TabIndex = 7;
            lblCatalogo.Text = "Catálogo disponible";
            // 
            // dgvCatalogo
            // 
            dgvCatalogo.AllowUserToAddRows = false;
            dgvCatalogo.AllowUserToDeleteRows = false;
            dgvCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvCatalogo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCatalogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalogo.Location = new Point(20, 124);
            dgvCatalogo.MultiSelect = false;
            dgvCatalogo.Name = "dgvCatalogo";
            dgvCatalogo.ReadOnly = true;
            dgvCatalogo.RowHeadersVisible = false;
            dgvCatalogo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalogo.Size = new Size(500, 215);
            dgvCatalogo.TabIndex = 8;
            dgvCatalogo.CellDoubleClick += dgvCatalogo_CellDoubleClick;
            dgvCatalogo.SelectionChanged += dgvCatalogo_SelectionChanged;
            // 
            // btnAgregarFav
            // 
            btnAgregarFav.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarFav.Enabled = false;
            btnAgregarFav.Location = new Point(20, 348);
            btnAgregarFav.Name = "btnAgregarFav";
            btnAgregarFav.Size = new Size(242, 34);
            btnAgregarFav.TabIndex = 9;
            btnAgregarFav.Text = "Agregar a favoritos";
            btnAgregarFav.UseVisualStyleBackColor = true;
            btnAgregarFav.Click += btnAgregarFav_Click;
            // 
            // btnReproducir
            // 
            btnReproducir.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReproducir.Enabled = false;
            btnReproducir.Location = new Point(278, 348);
            btnReproducir.Name = "btnReproducir";
            btnReproducir.Size = new Size(242, 34);
            btnReproducir.TabIndex = 10;
            btnReproducir.Text = "Reproducir";
            btnReproducir.UseVisualStyleBackColor = true;
            btnReproducir.Click += btnReproducir_Click;
            // 
            // lblFavoritos
            // 
            lblFavoritos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFavoritos.AutoSize = true;
            lblFavoritos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFavoritos.Location = new Point(20, 396);
            lblFavoritos.Name = "lblFavoritos";
            lblFavoritos.Size = new Size(95, 19);
            lblFavoritos.TabIndex = 11;
            lblFavoritos.Text = "Mis Favoritos";
            // 
            // lstFavoritos
            // 
            lstFavoritos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lstFavoritos.FormattingEnabled = true;
            lstFavoritos.ItemHeight = 20;
            lstFavoritos.Location = new Point(20, 420);
            lstFavoritos.Name = "lstFavoritos";
            lstFavoritos.Size = new Size(500, 124);
            lstFavoritos.TabIndex = 12;
            lstFavoritos.DoubleClick += ReproducirFavorito_Click;
            lstFavoritos.SelectedIndexChanged += lstFavoritos_SelectedIndexChanged;
            // 
            // btnQuitarFav
            // 
            btnQuitarFav.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnQuitarFav.Enabled = false;
            btnQuitarFav.Location = new Point(20, 560);
            btnQuitarFav.Name = "btnQuitarFav";
            btnQuitarFav.Size = new Size(500, 34);
            btnQuitarFav.TabIndex = 13;
            btnQuitarFav.Text = "Quitar favorito";
            btnQuitarFav.UseVisualStyleBackColor = true;
            btnQuitarFav.Click += btnQuitarFav_Click;
            // 
            // lblReproductor
            // 
            lblReproductor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblReproductor.AutoEllipsis = true;
            lblReproductor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReproductor.Location = new Point(540, 100);
            lblReproductor.Name = "lblReproductor";
            lblReproductor.Size = new Size(560, 20);
            lblReproductor.TabIndex = 14;
            lblReproductor.Text = "Reproductor";
            // 
            // pnlVideo
            // 
            pnlVideo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlVideo.BackColor = Color.Black;
            pnlVideo.BorderStyle = BorderStyle.FixedSingle;
            pnlVideo.Location = new Point(540, 124);
            pnlVideo.Name = "pnlVideo";
            pnlVideo.Size = new Size(560, 358);
            pnlVideo.TabIndex = 15;
            // 
            // tbTiempo
            // 
            tbTiempo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbTiempo.AutoSize = false;
            tbTiempo.Enabled = false;
            tbTiempo.Location = new Point(540, 490);
            tbTiempo.Maximum = 1000;
            tbTiempo.Name = "tbTiempo";
            tbTiempo.Size = new Size(460, 30);
            tbTiempo.TabIndex = 16;
            tbTiempo.TickStyle = TickStyle.None;
            tbTiempo.MouseDown += tbTiempo_MouseDown;
            tbTiempo.MouseUp += tbTiempo_MouseUp;
            tbTiempo.Scroll += tbTiempo_Scroll;
            // 
            // lblTiempo
            // 
            lblTiempo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTiempo.Location = new Point(1006, 494);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(94, 20);
            lblTiempo.TabIndex = 17;
            lblTiempo.Text = "00:00 / 00:00";
            lblTiempo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pbStreaming
            // 
            pbStreaming.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbStreaming.Location = new Point(540, 528);
            pbStreaming.Name = "pbStreaming";
            pbStreaming.Size = new Size(560, 18);
            pbStreaming.TabIndex = 18;
            // 
            // btnPlayPausa
            // 
            btnPlayPausa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPlayPausa.Enabled = false;
            btnPlayPausa.Location = new Point(540, 558);
            btnPlayPausa.Name = "btnPlayPausa";
            btnPlayPausa.Size = new Size(150, 36);
            btnPlayPausa.TabIndex = 19;
            btnPlayPausa.Text = "Pausar";
            btnPlayPausa.UseVisualStyleBackColor = true;
            btnPlayPausa.Click += btnPlayPausa_Click;
            // 
            // lblVolumen
            // 
            lblVolumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblVolumen.AutoSize = true;
            lblVolumen.Location = new Point(815, 566);
            lblVolumen.Name = "lblVolumen";
            lblVolumen.Size = new Size(65, 20);
            lblVolumen.TabIndex = 20;
            lblVolumen.Text = "Volumen:";
            // 
            // tbVolumen
            // 
            tbVolumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            tbVolumen.AutoSize = false;
            tbVolumen.Location = new Point(885, 560);
            tbVolumen.Maximum = 100;
            tbVolumen.Name = "tbVolumen";
            tbVolumen.Size = new Size(215, 32);
            tbVolumen.TabIndex = 21;
            tbVolumen.TickStyle = TickStyle.None;
            tbVolumen.Value = 80;
            tbVolumen.Scroll += tbVolumen_Scroll;
            // 
            // ClienteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 616);
            Controls.Add(tbVolumen);
            Controls.Add(lblVolumen);
            Controls.Add(btnPlayPausa);
            Controls.Add(pbStreaming);
            Controls.Add(lblTiempo);
            Controls.Add(tbTiempo);
            Controls.Add(pnlVideo);
            Controls.Add(lblReproductor);
            Controls.Add(btnQuitarFav);
            Controls.Add(lstFavoritos);
            Controls.Add(lblFavoritos);
            Controls.Add(btnReproducir);
            Controls.Add(btnAgregarFav);
            Controls.Add(dgvCatalogo);
            Controls.Add(lblCatalogo);
            Controls.Add(btnActualizar);
            Controls.Add(cmbCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(cmbTipo);
            Controls.Add(lblTipo);
            Controls.Add(btnCerrarSesion);
            Controls.Add(lblBienvenida);
            MinimumSize = new Size(980, 560);
            Name = "ClienteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Usuario común - Plataforma Streaming";
            Load += ClienteForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)tbVolumen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenida;
        private Button btnCerrarSesion;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblCategoria;
        private ComboBox cmbCategoria;
        private Button btnActualizar;
        private Label lblCatalogo;
        private DataGridView dgvCatalogo;
        private Button btnAgregarFav;
        private Button btnReproducir;
        private Label lblFavoritos;
        private ListBox lstFavoritos;
        private Button btnQuitarFav;
        private Label lblReproductor;
        private Panel pnlVideo;
        private TrackBar tbTiempo;
        private Label lblTiempo;
        private ProgressBar pbStreaming;
        private Button btnPlayPausa;
        private Label lblVolumen;
        private TrackBar tbVolumen;
    }
}
