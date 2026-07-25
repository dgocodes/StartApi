using System.ComponentModel.DataAnnotations;

namespace Start.Api.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}

public record AlterarSenhaRequest(string NovaSenha);

public record LoginResponse(
    string Token,
    string RefreshToken,
    string Nome,
    string Email,
    string Perfil,
    Guid? CodigoCliente,
    bool SenhaTemporaria
);
