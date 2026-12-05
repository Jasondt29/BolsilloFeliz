using BolsilloFeliz.Application.DTOs;

namespace WinFormsClient.DTOs
{
    public class LoginRespuestaDto
    {
        public string Token { get; set; } = "";

        public UsuarioDto? Usuario { get; set; }
    }
}