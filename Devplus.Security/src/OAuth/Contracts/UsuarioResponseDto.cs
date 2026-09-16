namespace Devplus.Security.OAuth.Contracts;

public class UsuarioResponseDto
{
    public long Id { get; set; }
    public string? Nome { get; set; }
    public string? Login { get; set; }
    public string? Email { get; set; }
    public string? Domain { get; set; }
    public bool Ativada { get; set; }              // ATIVAÇÃO GLOBAL (IdP) — "Bloqueado IdP" quando false
    public DateTime? Validade { get; set; }
    public bool EnabledInApp { get; set; } = true; // matrícula HABILITADA neste client_app (desativação por-sistema)
}