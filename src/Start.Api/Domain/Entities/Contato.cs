using Start.Api.Domain.Enums;

namespace Start.Api.Domain.Entities;

public class Contato : BaseAuditableEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public SetorContato Setor { get; set; }

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
}