using proxyStreaming;

namespace ClienteStreaming;

public partial class AdminForm : Form
{
    private const long MaxBytesPermitidos = 35L * 1024 * 1024; // ~35 MB (margen para Base64 en SOAP)

    private readonly Form _loginFormOriginal;
    private readonly Usuario _usuario;
    private string _rutaArchivo = "";
    private bool _esCierreVoluntario;

    public AdminForm(Form loginFormOriginal, Usuario usuario)
    {
        InitializeComponent();
        _loginFormOriginal = loginFormOriginal;
        _usuario = usuario;
        cmbTipo.SelectedIndex = 0;
    }

    #region 1. Gestión de Catálogo (SOAP)

    private async void AdminForm_Load(object? sender, EventArgs e)
    {
        lblBienvenida.Text = $"Administrador: {_usuario.Nombre}";
        await CargarCatalogoAsync();
    }

    private void btnSeleccionarArchivo_Click(object? sender, EventArgs e)
    {
        if (openFileDialogContenido.ShowDialog() != DialogResult.OK) return;

        _rutaArchivo = openFileDialogContenido.FileName;
        var info = new FileInfo(_rutaArchivo);

        lblArchivoSeleccionado.Text = $"{info.Name} ({info.Length / 1024.0 / 1024.0:F2} MB)";

        if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            txtTitulo.Text = Path.GetFileNameWithoutExtension(info.Name);

        string? tipoSugerido = info.Extension.ToLowerInvariant() switch
        {
            ".mp4" or ".mkv" or ".avi" or ".webm" => "Pelicula",
            ".mp3" or ".m4a" or ".wav" or ".ogg" => "Musica",
            _ => null
        };
        if (tipoSugerido is not null) cmbTipo.SelectedItem = tipoSugerido;
    }

    private async void btnSubir_Click(object? sender, EventArgs e)
    {
        string titulo = txtTitulo.Text.Trim();
        string tipo = cmbTipo.SelectedItem?.ToString() ?? "Musica";
        string categoria = txtCategoria.Text.Trim();

        if (string.IsNullOrEmpty(titulo))
        {
            MessageBox.Show("Ingresa un título para el contenido.", "Datos incompletos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(_rutaArchivo) || !File.Exists(_rutaArchivo))
        {
            MessageBox.Show("Selecciona un archivo para subir.", "Archivo requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (new FileInfo(_rutaArchivo).Length > MaxBytesPermitidos)
        {
            MessageBox.Show("El archivo supera el límite recomendado de 35 MB para envío vía SOAP.",
                "Archivo demasiado grande", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSubir.Enabled = false;
        try
        {
            byte[] datos = File.ReadAllBytes(_rutaArchivo);
            var res = await NuevoCliente().SubirContenidoAsync(
                titulo, tipo, categoria, Path.GetFileName(_rutaArchivo), datos);

            if (!res.Body.SubirContenidoResult)
            {
                MessageBox.Show("El servidor no pudo guardar el contenido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Contenido publicado correctamente en el servidor.",
                "Publicación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtTitulo.Clear();
            txtCategoria.Text = "General";
            _rutaArchivo = "";
            lblArchivoSeleccionado.Text = "Ningún archivo seleccionado";

            await CargarCatalogoAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al enviar el contenido al servicio web:\n" + ex.Message,
                "Error SOAP", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSubir.Enabled = true;
        }
    }

    private async Task CargarCatalogoAsync()
    {
        try
        {
            var res = await NuevoCliente().ObtenerCatalogoAsync();
            Contenido[] catalogo = res.Body.ObtenerCatalogoResult ?? [];

            dgvCatalogo.DataSource = null;
            dgvCatalogo.DataSource = catalogo.ToList();
            FormatearColumnasCatalogo();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al obtener el catálogo:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvCatalogo.CurrentRow?.DataBoundItem is not Contenido contenido)
        {
            MessageBox.Show("Selecciona un contenido de la tabla para eliminarlo.", "Sin selección",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(
                $"¿Eliminar \"{contenido.Titulo}\" del catálogo?\nSe borrará el archivo del servidor y de los favoritos.",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        btnEliminar.Enabled = false;
        try
        {
            if (await NuevoCliente().EliminarContenidoAsync(contenido.Id))
                await CargarCatalogoAsync();
            else
                MessageBox.Show("No se pudo eliminar el contenido seleccionado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al eliminar el contenido:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnEliminar.Enabled = true;
        }
    }

    private async void btnActualizar_Click(object? sender, EventArgs e) =>
        await CargarCatalogoAsync();

    #endregion

    #region 2. Auxiliares y cierre de sesión

    private static GestorStreamingSoapClient NuevoCliente() =>
        new(GestorStreamingSoapClient.EndpointConfiguration.GestorStreamingSoap);

    private void FormatearColumnasCatalogo()
    {
        if (dgvCatalogo.Columns["Id"] is { } colId) colId.Visible = false;
        if (dgvCatalogo.Columns["Titulo"] is { } colTit) colTit.HeaderText = "Título";
        if (dgvCatalogo.Columns["Categoria"] is { } colCat) colCat.HeaderText = "Categoría";
        if (dgvCatalogo.Columns["NombreArchivo"] is { } colArc) colArc.HeaderText = "Archivo";
        if (dgvCatalogo.Columns["TamanioBytes"] is { } colTam) colTam.HeaderText = "Tamaño (bytes)";
    }

    private void btnCerrarSesion_Click(object? sender, EventArgs e)
    {
        _esCierreVoluntario = true;
        _loginFormOriginal.Show();
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!_esCierreVoluntario) _loginFormOriginal.Close();
    }

    #endregion
}
