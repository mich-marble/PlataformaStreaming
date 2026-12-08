using System.Collections.Generic;

namespace ServidorWebStreaming.Modelos
{
    public class DatosSistema
    {
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public List<Contenido> Contenidos { get; set; } = new List<Contenido>();
        public List<Favorito> Favoritos { get; set; } = new List<Favorito>();
    }
}
