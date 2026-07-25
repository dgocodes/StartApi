using Start.Api.Domain.Enums;

namespace Start.Api.Domain.Entities;

public class Usuario : BaseAuditableEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; }

    // FK Nulável: Obrigatório na regra de negócio se Perfil == Cliente
    public Guid? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public bool SenhaTemporaria { get; set; } = true; 
}
