using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Start.Api.Domain.Entities;

namespace Start.Api.Infrastructure.Persistence.Configurations;

public class ContatoConfiguration : IEntityTypeConfiguration<Contato>
{
    public void Configure(EntityTypeBuilder<Contato> builder)
    {
        builder.ToTable("Contatos");

        builder.HasKey(ct => ct.Id);

        builder.Property(ct => ct.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ct => ct.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(ct => ct.Telefone)
            .HasMaxLength(20);

        builder.Property(ct => ct.Setor)
            .IsRequired()
            .HasConversion<int>();
    }
}
