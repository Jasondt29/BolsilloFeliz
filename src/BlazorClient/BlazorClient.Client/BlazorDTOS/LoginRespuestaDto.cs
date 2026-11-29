namespace BlazorClient.Client.BlazorDTOS;

public class LoginRespuestaDto
{
    public string Token { get; set; } = string.Empty;

    public UsuarioDto? Usuario { get; set; }
}