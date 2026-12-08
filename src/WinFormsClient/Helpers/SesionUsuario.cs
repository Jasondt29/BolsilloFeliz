using BolsilloFeliz.Application.DTOs;
using WinFormsClient.DTOs;

namespace WinFormsClient.Helpers
{
    public static class SesionUsuario
    {
        public static string Token { get; private set; } = "";

        public static UsuarioDto? Usuario { get; private set; }

        public static int IdUsuario =>
            Usuario?.IdUsuario ?? 0;

        public static string NombreCompleto =>
            $"{Usuario?.Nombres} {Usuario?.Apellidos}".Trim();

        public static string Email =>
            Usuario?.Email ?? "";

        public static bool EstaAutenticado =>
            !string.IsNullOrWhiteSpace(Token)
            && Usuario != null;

        public static void IniciarSesion(
            LoginRespuestaDto respuesta)
        {
            if (string.IsNullOrWhiteSpace(respuesta.Token)
                || respuesta.Usuario == null)
            {
                throw new InvalidOperationException(
                    "La respuesta de autenticación no es válida.");
            }

            Token = respuesta.Token;
            Usuario = respuesta.Usuario;
        }

        public static void CerrarSesion()
        {
            Token = "";
            Usuario = null;
        }
    }
}