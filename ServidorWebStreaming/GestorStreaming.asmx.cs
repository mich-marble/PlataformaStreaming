using System;
using System.Collections.Generic;
using System.Web.Services;
using ServidorWebStreaming.Clases;
using ServidorWebStreaming.Modelos;

namespace ServidorWebStreaming
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class GestorStreaming : WebService
    {
        [WebMethod]
        public Usuario IniciarSesion(string username, string password)
        {
            try { return RepositorioDatos.ValidarLogin(username, password); }
            catch (Exception) { return null; }
        }

        [WebMethod]
        public bool RegistrarUsuario(string username, string password, string nombre)
        {
            try { return RepositorioDatos.RegistrarUsuario(username, password, nombre); }
            catch (Exception) { return false; }
        }

        [WebMethod]
        public List<Contenido> ObtenerCatalogo()
        {
            try { return RepositorioDatos.ObtenerCatalogo(); }
            catch (Exception) { return new List<Contenido>(); }
        }

        [WebMethod]
        public bool SubirContenido(string titulo, string tipo, string categoria, string nombreArchivo, byte[] datos)
        {
            try { return RepositorioDatos.GuardarContenido(titulo, tipo, categoria, nombreArchivo, datos); }
            catch (Exception) { return false; }
        }

        [WebMethod]
        public bool EliminarContenido(int contenidoId)
        {
            try { return RepositorioDatos.EliminarContenido(contenidoId); }
            catch (Exception) { return false; }
        }

        [WebMethod]
        public List<Contenido> ObtenerFavoritos(string username)
        {
            try { return RepositorioDatos.ObtenerFavoritos(username); }
            catch (Exception) { return new List<Contenido>(); }
        }

        [WebMethod]
        public bool AgregarFavorito(string username, int contenidoId)
        {
            try { return RepositorioDatos.AgregarFavorito(username, contenidoId); }
            catch (Exception) { return false; }
        }

        [WebMethod]
        public bool QuitarFavorito(string username, int contenidoId)
        {
            try { return RepositorioDatos.QuitarFavorito(username, contenidoId); }
            catch (Exception) { return false; }
        }

        [WebMethod]
        public byte[] DescargarContenido(int contenidoId, long offset, int cantidad)
        {
            try { return RepositorioDatos.ObtenerBytesContenido(contenidoId, offset, cantidad); }
            catch (Exception) { return null; }
        }
    }
}
