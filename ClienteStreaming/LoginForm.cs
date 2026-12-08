using proxyStreaming;

namespace ClienteStreaming;

public partial class LoginForm : Form
{
    private bool _modoRegistro;

    public LoginForm()
    {
        InitializeComponent();
        AplicarModo(false);
    }

    #region 1. Acceso y Registro (SOAP)

    private async void btnIniciarSesion_Click(object? sender, EventArgs e)
    {
        if (_modoRegistro)
        {
            AplicarModo(false);
            return;
        }

        string user = txtUsuario.Text.Trim();
        string pass = txtPassword.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            MessageBox.Show("Ingresa usuario y contraseña.", "Datos incompletos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        HabilitarBotones(false);
        try
        {
            var res = await NuevoCliente().IniciarSesionAsync(user, pass);
            Usuario? usuario = res.Body.IniciarSesionResult;

            if (usuario is null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtPassword.Clear();

            Form siguiente = string.Equals(usuario.Rol, "Admin", StringComparison.OrdinalIgnoreCase)
                ? new AdminForm(this, usuario)
                : new ClienteForm(this, usuario);

            siguiente.Show();
            Hide();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo conectar al servicio web:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            HabilitarBotones(true);
        }
    }

    private async void btnCrearCuenta_Click(object? sender, EventArgs e)
    {
        if (!_modoRegistro)
        {
            txtNombre.Clear();
            AplicarModo(true);
            return;
        }

        string user = txtUsuario.Text.Trim();
        string pass = txtPassword.Text;
        string nombre = txtNombre.Text.Trim();

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(nombre))
        {
            MessageBox.Show("Todos los campos son obligatorios.", "Datos incompletos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        HabilitarBotones(false);
        try
        {
            var res = await NuevoCliente().RegistrarUsuarioAsync(user, pass, nombre);
            if (res.Body.RegistrarUsuarioResult)
            {
                txtPassword.Clear();
                txtNombre.Clear();
                AplicarModo(false);
                MessageBox.Show("Cuenta creada correctamente. Ya puedes iniciar sesión.", "Registro exitoso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("El nombre de usuario ya existe.", "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al conectar con el servicio web:\n" + ex.Message, "Error SOAP",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            HabilitarBotones(true);
        }
    }

    #endregion

    #region 2. Auxiliares e interfaz

    private static GestorStreamingSoapClient NuevoCliente() =>
        new(GestorStreamingSoapClient.EndpointConfiguration.GestorStreamingSoap);

    private void HabilitarBotones(bool activo) =>
        btnIniciarSesion.Enabled = btnCrearCuenta.Enabled = activo;

    private void AplicarModo(bool esRegistro)
    {
        _modoRegistro = esRegistro;
        lblModo.Text = esRegistro ? "Crear cuenta nueva" : "Iniciar sesión";
        lblNombre.Visible = txtNombre.Visible = esRegistro;
        btnIniciarSesion.Text = esRegistro ? "Volver" : "Iniciar sesión";
        btnCrearCuenta.Text = esRegistro ? "Registrarse" : "Crear cuenta";

        int yBotones = esRegistro ? 300 : 240;
        btnIniciarSesion.Location = new Point(45, yBotones);
        btnCrearCuenta.Location = new Point(235, yBotones);
        ClientSize = new Size(455, esRegistro ? 365 : 310);
        AcceptButton = esRegistro ? btnCrearCuenta : btnIniciarSesion;
    }

    #endregion
}
