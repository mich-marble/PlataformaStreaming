namespace ServidorWebStreaming.Modelos
{
    public class Contenido
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Tipo { get; set; } = ""; // "Musica" o "Pelicula"
        public string Categoria { get; set; } = "";
        public string NombreArchivo { get; set; } = "";
        public long TamanioBytes { get; set; }
    }
}
