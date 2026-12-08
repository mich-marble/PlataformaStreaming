using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using proxyStreaming;

namespace ClienteStreaming;

public partial class ClienteForm : Form
{
    private const int TamanoBloque = 512 * 1024;  // 512 KB por bloque SOAP
    private const int BuferInicial = 1024 * 1024; // 1 MB de búfer inicial antes de reproducir

    private readonly Form _loginFormOriginal;
    private readonly Usuario _usuario;
    private readonly List<string> _archivosTemporales = [];
    private List<Contenido> _catalogo = [];
    private CancellationTokenSource? _ctsStreaming;
    private LibVLC? _libVlc;
    private MediaPlayer? _mediaPlayer;
    private Media? _mediaActual;
    private VideoView? _videoView;
    private PictureBox? _pbPortada;
    private Label? _lblMusica;
    private bool _enPausa;
    private bool _arrastrandoTiempo;
    private bool _cargandoFiltros;
    private bool _esCierreVoluntario;

    public ClienteForm(Form loginFormOriginal, Usuario usuario)
    {
        InitializeComponent();
        _loginFormOriginal = loginFormOriginal;
        _usuario = usuario;
        InicializarReproductor();
    }

    #region 1. Catálogo y Favoritos (SOAP)

    private async void ClienteForm_Load(object? sender, EventArgs e)
    {
        lblBienvenida.Text = $"Hola, {_usuario.Nombre}";
        await CargarCatalogoAsync();
        await CargarFavoritosAsync();
    }

    private async Task CargarCatalogoAsync()
    {
        try
        {
            var res = await NuevoCliente().ObtenerCatalogoAsync();
            _catalogo = [.. (res.Body.ObtenerCatalogoResult ?? [])];

            _cargandoFiltros = true;
            cmbTipo.DataSource = new[] { "Todas" }.Concat(_catalogo.Select(c => c.Tipo).Distinct()).ToList();
            cmbCategoria.DataSource = new[] { "Todas" }.Concat(_catalogo.Select(c => c.Categoria).Distinct()).ToList();
            _cargandoFiltros = false;

            AplicarFiltros();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al obtener el catálogo:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CargarFavoritosAsync()
    {
        try
        {
            var res = await NuevoCliente().ObtenerFavoritosAsync(_usuario.Username);
            lstFavoritos.DataSource = null;
            lstFavoritos.DisplayMember = "Titulo";
            lstFavoritos.DataSource = (res.Body.ObtenerFavoritosResult ?? []).ToList();
            ActualizarBotonesFavoritos();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al cargar favoritos:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnAgregarFav_Click(object? sender, EventArgs e)
    {
        if (dgvCatalogo.CurrentRow?.DataBoundItem is not Contenido contenido) return;

        try
        {
            var res = await NuevoCliente().AgregarFavoritoAsync(_usuario.Username, contenido.Id);
            if (res.Body.AgregarFavoritoResult)
            {
                await CargarFavoritosAsync();
                MessageBox.Show($"\"{contenido.Titulo}\" se agregó a tus favoritos.",
                    "Favoritos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"\"{contenido.Titulo}\" ya se encuentra en tus favoritos.",
                    "Favoritos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al agregar a favoritos:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnQuitarFav_Click(object? sender, EventArgs e)
    {
        if (lstFavoritos.SelectedItem is not Contenido contenido) return;

        try
        {
            var res = await NuevoCliente().QuitarFavoritoAsync(_usuario.Username, contenido.Id);
            if (res.Body.QuitarFavoritoResult)
                await CargarFavoritosAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al quitar de favoritos:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnActualizar_Click(object? sender, EventArgs e)
    {
        await CargarCatalogoAsync();
        await CargarFavoritosAsync();
    }

    #endregion

    #region 2. Streaming progresivo (SOAP)

    // Descarga el contenido en bloques de 512 KB vía SOAP e inicia la reproducción tras el búfer inicial
    private async Task DescargarYReproducirAsync(Contenido contenido)
    {
        CancelarStreaming();
        _mediaPlayer?.Stop();
        RestablecerControlesReproductor();

        _ctsStreaming = new CancellationTokenSource();
        CancellationToken token = _ctsStreaming.Token;

        string ext = Path.GetExtension(contenido.NombreArchivo).ToLowerInvariant();
        string rutaTemp = Path.Combine(Path.GetTempPath(), $"streaming_{contenido.Id}_{Guid.NewGuid():N}{ext}");
        _archivosTemporales.Add(rutaTemp);

        pbStreaming.Value = 0;
        lblReproductor.Text = $"Cargando: {contenido.Titulo}";
        btnReproducir.Enabled = false;

        try
        {
            var clienteWs = NuevoCliente();
            long totalBytes = contenido.TamanioBytes;
            long limiteSecuencial = totalBytes;
            long bytesDescargados = 0;
            bool reproduccionIniciada = false;

            using var fs = new FileStream(rutaTemp, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
            if (totalBytes > 0)
                fs.SetLength(totalBytes);

            // En archivos MP4/M4A/MKV grandes, se descarga primero el bloque final (índice de video)
            if (totalBytes > BuferInicial + TamanoBloque && ext is ".mp4" or ".m4a" or ".mkv")
            {
                long offsetCola = totalBytes - TamanoBloque;
                var resCola = await clienteWs.DescargarContenidoAsync(contenido.Id, offsetCola, TamanoBloque);
                byte[]? bloqueCola = resCola.Body.DescargarContenidoResult;

                if (token.IsCancellationRequested) return;
                if (bloqueCola is null || bloqueCola.Length == 0)
                {
                    lblReproductor.Text = "Reproductor";
                    MessageBox.Show("El archivo no está disponible en el servidor.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                fs.Seek(offsetCola, SeekOrigin.Begin);
                await fs.WriteAsync(bloqueCola, token);
                await fs.FlushAsync(token);

                limiteSecuencial = offsetCola;
                bytesDescargados += bloqueCola.Length;
                ActualizarProgreso(bytesDescargados, totalBytes);
            }

            // Descarga secuencial por bloques de 512 KB vía SOAP
            long offset = 0;
            while (!token.IsCancellationRequested && (totalBytes <= 0 || offset < limiteSecuencial))
            {
                int cantidad = totalBytes > 0
                    ? (int)Math.Min(TamanoBloque, limiteSecuencial - offset)
                    : TamanoBloque;

                var res = await clienteWs.DescargarContenidoAsync(contenido.Id, offset, cantidad);
                byte[]? bloque = res.Body.DescargarContenidoResult;

                if (token.IsCancellationRequested) return;

                if (bloque is null)
                {
                    if (!reproduccionIniciada)
                    {
                        lblReproductor.Text = "Reproductor";
                        MessageBox.Show("El archivo no está disponible en el servidor.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                if (bloque.Length == 0) break;

                fs.Seek(offset, SeekOrigin.Begin);
                await fs.WriteAsync(bloque, token);
                await fs.FlushAsync(token);

                offset += bloque.Length;
                bytesDescargados += bloque.Length;
                ActualizarProgreso(bytesDescargados, totalBytes);

                // Al completar el búfer inicial (~1 MB), inicia la reproducción en el VideoView integrado
                if (!reproduccionIniciada && (offset >= BuferInicial || (totalBytes > 0 && offset >= limiteSecuencial)))
                {
                    reproduccionIniciada = true;
                    ActualizarBotonesCatalogo();
                    IniciarReproduccionInterna(rutaTemp, contenido);
                }
            }

            if (!token.IsCancellationRequested)
            {
                pbStreaming.Value = 100;
                if (!reproduccionIniciada && bytesDescargados > 0)
                    IniciarReproduccionInterna(rutaTemp, contenido);
            }
        }
        catch (OperationCanceledException)
        {
            // Se canceló al seleccionar otro contenido o cerrar sesión
        }
        catch (Exception ex)
        {
            if (!token.IsCancellationRequested)
            {
                lblReproductor.Text = "Reproductor";
                MessageBox.Show("Error al reproducir el contenido:\n" + ex.Message, "Error SOAP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            if (!token.IsCancellationRequested)
                ActualizarBotonesCatalogo();
        }
    }

    private async void btnReproducir_Click(object? sender, EventArgs e)
    {
        if (dgvCatalogo.CurrentRow?.DataBoundItem is Contenido c)
            await DescargarYReproducirAsync(c);
    }

    private async void dgvCatalogo_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvCatalogo.Rows[e.RowIndex].DataBoundItem is Contenido c)
            await DescargarYReproducirAsync(c);
    }

    private async void ReproducirFavorito_Click(object? sender, EventArgs e)
    {
        if (lstFavoritos.SelectedItem is Contenido c)
            await DescargarYReproducirAsync(c);
    }

    #endregion

    #region 3. Controles del reproductor

    private void btnPlayPausa_Click(object? sender, EventArgs e)
    {
        if (_mediaPlayer is null) return;
        _enPausa = !_enPausa;
        _mediaPlayer.SetPause(_enPausa);
        btnPlayPausa.Text = _enPausa ? "Reanudar" : "Pausar";
    }

    private void tbVolumen_Scroll(object? sender, EventArgs e)
    {
        if (_mediaPlayer is not null)
            _mediaPlayer.Volume = tbVolumen.Value;
    }

    private void tbTiempo_MouseDown(object? sender, MouseEventArgs e) => _arrastrandoTiempo = true;

    private void tbTiempo_Scroll(object? sender, EventArgs e)
    {
        if (_mediaPlayer is null || _mediaPlayer.Length <= 0) return;
        long ms = (long)(_mediaPlayer.Length * (tbTiempo.Value / 1000.0));
        lblTiempo.Text = $"{FormatearTiempo(ms)} / {FormatearTiempo(_mediaPlayer.Length)}";
    }

    private void tbTiempo_MouseUp(object? sender, MouseEventArgs e)
    {
        AplicarPosicionTiempo();
        _arrastrandoTiempo = false;
    }

    #endregion

    #region 4. Auxiliares de reproductor, filtros y cierre

    private static GestorStreamingSoapClient NuevoCliente() =>
        new(GestorStreamingSoapClient.EndpointConfiguration.GestorStreamingSoap);

    private void InicializarReproductor()
    {
        if (DesignMode) return;

        Core.Initialize();
        _libVlc = new LibVLC();
        _mediaPlayer = new MediaPlayer(_libVlc) { Volume = tbVolumen.Value };
        _mediaPlayer.TimeChanged += MediaPlayer_TimeChanged;
        _mediaPlayer.EndReached += (_, _) =>
        {
            if (!IsDisposed)
                BeginInvoke(RestablecerControlesReproductor);
        };

        _videoView = new VideoView
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black,
            MediaPlayer = _mediaPlayer
        };

        _pbPortada = new PictureBox
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black,
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false
        };

        _lblMusica = new Label
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Black,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        pnlVideo.Controls.Add(_videoView);
        pnlVideo.Controls.Add(_pbPortada);
        pnlVideo.Controls.Add(_lblMusica);
    }

    private void IniciarReproduccionInterna(string rutaTemp, Contenido contenido)
    {
        if (_libVlc is null || _mediaPlayer is null || _videoView is null || _pbPortada is null || _lblMusica is null)
            return;

        bool esMusica = string.Equals(contenido.Tipo, "Musica", StringComparison.OrdinalIgnoreCase);

        _videoView.Visible = !esMusica;
        _pbPortada.Visible = false;
        _lblMusica.Visible = esMusica;
        _lblMusica.Text = $"♪\n{contenido.Titulo}";

        _mediaActual?.Dispose();
        var media = new Media(_libVlc, rutaTemp, FromType.FromPath);
        _mediaActual = media;

        if (esMusica)
        {
            // Dentro de IniciarReproduccionInterna, al configurar `if (esMusica)`:
            media.MetaChanged += (_, e) =>
            {
                if (e.MetadataType == MetadataType.ArtworkURL)
                    MostrarPortada(media, media.Meta(MetadataType.ArtworkURL));
            };

            media.ParsedChanged += (_, e) =>
            {
                if (e.ParsedStatus == MediaParsedStatus.Done)
                    MostrarPortada(media, media.Meta(MetadataType.ArtworkURL));
            };

            _ = media.Parse(MediaParseOptions.ParseLocal);
        }

        _mediaPlayer.Play(media);
        _mediaPlayer.Volume = tbVolumen.Value;

        if (esMusica)
            MostrarPortada(media, media.Meta(MetadataType.ArtworkURL));

        _enPausa = false;
        lblReproductor.Text = $"Reproduciendo: {contenido.Titulo}";
        btnPlayPausa.Text = "Pausar";
        btnPlayPausa.Enabled = true;
        tbTiempo.Enabled = true;
    }

    private void MostrarPortada(Media media, string? artworkUrl)
    {
        if (string.IsNullOrEmpty(artworkUrl) || IsDisposed || !ReferenceEquals(media, _mediaActual))
            return;

        BeginInvoke(() =>
        {
            if (IsDisposed || !ReferenceEquals(media, _mediaActual) || _pbPortada is null || _lblMusica is null)
                return;

            try
            {
                string rutaImg = new Uri(artworkUrl).LocalPath;
                if (!File.Exists(rutaImg)) return;

                using var ms = new MemoryStream(File.ReadAllBytes(rutaImg));
                _pbPortada.Image?.Dispose();
                _pbPortada.Image = Image.FromStream(ms);

                _lblMusica.Visible = false;
                _pbPortada.Visible = true;
            }
            catch { }
        });
    }

    private void RestablecerControlesReproductor()
    {
        _enPausa = false;
        _arrastrandoTiempo = false;
        btnPlayPausa.Text = "Pausar";
        btnPlayPausa.Enabled = false;
        tbTiempo.Value = 0;
        tbTiempo.Enabled = false;
        lblTiempo.Text = "00:00 / 00:00";
        if (_pbPortada is not null) _pbPortada.Visible = false;
        if (_lblMusica is not null) _lblMusica.Visible = false;
        if (_videoView is not null) _videoView.Visible = true;
    }

    private void MediaPlayer_TimeChanged(object? sender, MediaPlayerTimeChangedEventArgs e)
    {
        if (IsDisposed || _mediaPlayer is null) return;
        long duracion = _mediaPlayer.Length;
        if (duracion <= 0) return;

        BeginInvoke(() =>
        {
            if (IsDisposed || _arrastrandoTiempo) return;
            tbTiempo.Value = Math.Clamp((int)(e.Time * 1000 / duracion), 0, 1000);
            lblTiempo.Text = $"{FormatearTiempo(e.Time)} / {FormatearTiempo(duracion)}";
        });
    }

    private void AplicarPosicionTiempo()
    {
        if (_mediaPlayer is null || _mediaPlayer.Length <= 0) return;

        float objetivo = tbTiempo.Value / 1000f;
        float maxDescargado = pbStreaming.Value / 100f;

        // Evita saltar más allá de lo ya descargado mientras el streaming progresivo sigue activo
        if (pbStreaming.Value < 100 && objetivo > maxDescargado)
        {
            objetivo = Math.Max(0f, maxDescargado - 0.02f);
            tbTiempo.Value = (int)(objetivo * 1000);
        }

        _mediaPlayer.Position = objetivo;
    }

    private static string FormatearTiempo(long ms)
    {
        var t = TimeSpan.FromMilliseconds(Math.Max(0, ms));
        return t.TotalHours >= 1 ? t.ToString(@"hh\:mm\:ss") : t.ToString(@"mm\:ss");
    }

    private void ActualizarProgreso(long descargados, long total)
    {
        if (total > 0)
            pbStreaming.Value = Math.Clamp((int)(descargados * 100 / total), 0, 100);
    }

    private void CancelarStreaming()
    {
        _ctsStreaming?.Cancel();
        _ctsStreaming?.Dispose();
        _ctsStreaming = null;
    }

    private void AplicarFiltros()
    {
        string tipo = cmbTipo.SelectedItem?.ToString() ?? "Todas";
        string categoria = cmbCategoria.SelectedItem?.ToString() ?? "Todas";

        dgvCatalogo.DataSource = _catalogo
            .Where(c => (tipo == "Todas" || c.Tipo == tipo) &&
                        (categoria == "Todas" || c.Categoria == categoria))
            .ToList();

        if (dgvCatalogo.Columns["Id"] is { } colId) colId.Visible = false;
        if (dgvCatalogo.Columns["Titulo"] is { } colTit) colTit.HeaderText = "Título";
        if (dgvCatalogo.Columns["Categoria"] is { } colCat) colCat.HeaderText = "Categoría";
        if (dgvCatalogo.Columns["NombreArchivo"] is { } colArc) colArc.HeaderText = "Archivo";
        if (dgvCatalogo.Columns["TamanioBytes"] is { } colTam) colTam.HeaderText = "Tamaño (bytes)";

        ActualizarBotonesCatalogo();
    }

    private void Filtros_Changed(object? sender, EventArgs e)
    {
        if (!_cargandoFiltros) AplicarFiltros();
    }

    private void ActualizarBotonesCatalogo() =>
        btnAgregarFav.Enabled = btnReproducir.Enabled = dgvCatalogo.CurrentRow is not null;

    private void ActualizarBotonesFavoritos() =>
        btnQuitarFav.Enabled = lstFavoritos.SelectedItem is not null;

    private void dgvCatalogo_SelectionChanged(object? sender, EventArgs e) => ActualizarBotonesCatalogo();
    private void lstFavoritos_SelectedIndexChanged(object? sender, EventArgs e) => ActualizarBotonesFavoritos();

    private void LiberarReproductor()
    {
        _mediaPlayer?.Stop();
        if (_videoView is not null) _videoView.MediaPlayer = null;
        _mediaActual?.Dispose();
        _mediaPlayer?.Dispose();
        _libVlc?.Dispose();
        _pbPortada?.Image?.Dispose();
        _mediaActual = null;
        _mediaPlayer = null;
        _libVlc = null;
    }

    private void LimpiarArchivosTemporales()
    {
        foreach (string ruta in _archivosTemporales)
        {
            try { if (File.Exists(ruta)) File.Delete(ruta); }
            catch { }
        }
        _archivosTemporales.Clear();
    }

    private void btnCerrarSesion_Click(object? sender, EventArgs e)
    {
        _esCierreVoluntario = true;
        _loginFormOriginal.Show();
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CancelarStreaming();
        LiberarReproductor();
        LimpiarArchivosTemporales();
        base.OnFormClosing(e);
        if (!_esCierreVoluntario) _loginFormOriginal.Close();
    }

    #endregion
}
