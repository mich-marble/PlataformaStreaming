using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using ServidorWebStreaming.Modelos;

namespace ServidorWebStreaming.Clases
{
    public static class RepositorioDatos
    {
        // Candado para evitar escrituras simultáneas si varios clientes hacen peticiones al mismo tiempo
        private static readonly object LockObj = new object();

        // Convierte los objetos de DatosSistema a archivo XML (datos.xml) y viceversa
        private static readonly XmlSerializer Serializador = new XmlSerializer(typeof(DatosSistema));

        // Datos cargados en memoria desde datos.xml
        private static DatosSistema _datos;

        // Rutas físicas en la raíz del sitio web (datos.xml y carpeta Media/)
        private static string RutaXml => Path.Combine(HttpRuntime.AppDomainAppPath, "datos.xml");
        private static string RutaMedia => Path.Combine(HttpRuntime.AppDomainAppPath, "Media");

        // --- 1. Usuarios ---

        public static Usuario ValidarLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            lock (LockObj)
            {
                CargarDatos();
                var u = _datos.Usuarios.FirstOrDefault(x => EsIgual(x.Username, username.Trim()) && x.Password == password);
                if (u == null) return null;

                // Se devuelve una copia sin contraseña por seguridad
                return new Usuario { Username = u.Username, Nombre = u.Nombre, Rol = u.Rol };
            }
        }

        public static bool RegistrarUsuario(string username, string password, string nombre)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(nombre))
                return false;

            lock (LockObj)
            {
                CargarDatos();
                string user = username.Trim();
                if (_datos.Usuarios.Any(x => EsIgual(x.Username, user)))
                    return false;

                _datos.Usuarios.Add(new Usuario { Username = user, Password = password, Nombre = nombre.Trim(), Rol = "Usuario" });
                GuardarCambios();
                return true;
            }
        }

        // --- 2. Catálogo y Archivos ---

        public static List<Contenido> ObtenerCatalogo()
        {
            lock (LockObj)
            {
                CargarDatos();
                return new List<Contenido>(_datos.Contenidos);
            }
        }

        public static bool GuardarContenido(string titulo, string tipo, string categoria, string nombreArchivo, byte[] datos)
        {
            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(tipo) ||
                string.IsNullOrWhiteSpace(nombreArchivo) || datos == null || datos.Length == 0)
                return false;

            lock (LockObj)
            {
                CargarDatos();
                Directory.CreateDirectory(RutaMedia);

                int nuevoId = _datos.Contenidos.Count > 0 ? _datos.Contenidos.Max(c => c.Id) + 1 : 1;
                string nombreLimpio = Path.GetFileName(nombreArchivo);
                string nombreFinal = File.Exists(Path.Combine(RutaMedia, nombreLimpio))
                    ? $"{nuevoId}_{nombreLimpio}"
                    : nombreLimpio;

                // Guarda el archivo multimedia en la carpeta Media/ del servidor
                File.WriteAllBytes(Path.Combine(RutaMedia, nombreFinal), datos);

                _datos.Contenidos.Add(new Contenido
                {
                    Id = nuevoId,
                    Titulo = titulo.Trim(),
                    Tipo = tipo.Trim(),
                    Categoria = string.IsNullOrWhiteSpace(categoria) ? "General" : categoria.Trim(),
                    NombreArchivo = nombreFinal,
                    TamanioBytes = datos.Length
                });

                GuardarCambios();
                return true;
            }
        }

        public static bool EliminarContenido(int contenidoId)
        {
            lock (LockObj)
            {
                CargarDatos();
                var contenido = _datos.Contenidos.FirstOrDefault(c => c.Id == contenidoId);
                if (contenido == null) return false;

                string ruta = Path.Combine(RutaMedia, contenido.NombreArchivo);
                if (File.Exists(ruta)) File.Delete(ruta);

                _datos.Contenidos.Remove(contenido);
                _datos.Favoritos.RemoveAll(f => f.ContenidoId == contenidoId);
                GuardarCambios();
                return true;
            }
        }

        public static byte[] ObtenerBytesContenido(int contenidoId, long offset, int cantidad)
        {
            if (offset < 0 || cantidad <= 0) return null;

            string ruta;
            lock (LockObj)
            {
                CargarDatos();
                var contenido = _datos.Contenidos.FirstOrDefault(c => c.Id == contenidoId);
                if (contenido == null) return null;
                ruta = Path.Combine(RutaMedia, contenido.NombreArchivo);
            }

            if (!File.Exists(ruta)) return null;

            // Lee solo el bloque solicitado (streaming progresivo) permitiendo múltiples clientes en paralelo
            using (var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (offset >= fs.Length) return new byte[0];

                fs.Seek(offset, SeekOrigin.Begin);
                int bytesPorLeer = (int)Math.Min(cantidad, fs.Length - offset);
                byte[] buffer = new byte[bytesPorLeer];
                int totalLeido = 0;

                while (totalLeido < bytesPorLeer)
                {
                    int leido = fs.Read(buffer, totalLeido, bytesPorLeer - totalLeido);
                    if (leido <= 0) break;
                    totalLeido += leido;
                }

                if (totalLeido == bytesPorLeer) return buffer;

                byte[] exacto = new byte[totalLeido];
                Buffer.BlockCopy(buffer, 0, exacto, 0, totalLeido);
                return exacto;
            }
        }

        // --- 3. Favoritos ---

        public static bool AgregarFavorito(string username, int contenidoId)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;

            lock (LockObj)
            {
                CargarDatos();
                string user = username.Trim();

                if (!_datos.Contenidos.Any(c => c.Id == contenidoId) ||
                    _datos.Favoritos.Any(f => EsIgual(f.Username, user) && f.ContenidoId == contenidoId))
                    return false;

                _datos.Favoritos.Add(new Favorito { Username = user, ContenidoId = contenidoId });
                GuardarCambios();
                return true;
            }
        }

        public static bool QuitarFavorito(string username, int contenidoId)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;

            lock (LockObj)
            {
                CargarDatos();
                int eliminados = _datos.Favoritos.RemoveAll(f => EsIgual(f.Username, username.Trim()) && f.ContenidoId == contenidoId);
                if (eliminados == 0) return false;

                GuardarCambios();
                return true;
            }
        }

        public static List<Contenido> ObtenerFavoritos(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return new List<Contenido>();

            lock (LockObj)
            {
                CargarDatos();
                var ids = _datos.Favoritos
                    .Where(f => EsIgual(f.Username, username.Trim()))
                    .Select(f => f.ContenidoId)
                    .ToList();

                return _datos.Contenidos.Where(c => ids.Contains(c.Id)).ToList();
            }
        }

        // --- Métodos auxiliares ---

        // Carga datos.xml al primer acceso o crea los usuarios iniciales si aún no existe
        private static void CargarDatos()
        {
            if (_datos != null) return;

            Directory.CreateDirectory(RutaMedia);

            if (File.Exists(RutaXml))
            {
                try
                {
                    using (var fs = File.OpenRead(RutaXml))
                        _datos = Serializador.Deserialize(fs) as DatosSistema;
                }
                catch { _datos = null; }
            }

            if (_datos == null)
                _datos = new DatosSistema();

            if (_datos.Usuarios.Count == 0)
            {
                _datos.Usuarios.Add(new Usuario { Username = "admin", Password = "1234", Nombre = "Administrador", Rol = "Admin" });
                _datos.Usuarios.Add(new Usuario { Username = "demo", Password = "1234", Nombre = "Usuario Demo", Rol = "Usuario" });
                GuardarCambios();
            }
        }

        // Guarda el estado actual de _datos en el archivo datos.xml
        private static void GuardarCambios()
        {
            using (var fs = File.Create(RutaXml))
                Serializador.Serialize(fs, _datos);
        }

        // Compara textos sin distinguir entre mayúsculas y minúsculas
        private static bool EsIgual(string a, string b) =>
            string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
