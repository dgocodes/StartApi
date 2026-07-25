namespace Start.Api.Domain.Entities;

public class Cliente : BaseAuditableEntity
{
    public string RazaoSocial { get; set; } = string.Empty;
    public string NomeFantasia { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public string CodigoAmazon { get; set; } = string.Empty;

    // Relacionamento 1:N com Contatos
    public ICollection<Contato> Contatos { get; set; } = new List<Contato>();

    // Relacionamento com Usuários do perfil Cliente
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
