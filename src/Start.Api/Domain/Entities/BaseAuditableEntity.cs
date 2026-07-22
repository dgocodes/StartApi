namespace Start.Api.Domain.Entities;

public abstract class BaseAuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Campos de Auditoria
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public string CriadoPor { get; set; } = string.Empty;
    public DateTime? DataAlteracao { get; set; }
    public string? AlteradoPor { get; set; }

    // Soft Delete (Exclusão Lógica)
    public bool IsDeleted { get; set; }
    public DateTime? DataExclusao { get; set; }
    public string? ExcluidoPor { get; set; }
}
