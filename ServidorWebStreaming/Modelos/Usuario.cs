namespace ServidorWebStreaming.Modelos
{
    public class Usuario
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Rol { get; set; } = "Usuario"; // "Admin" o "Usuario"
    }
}
