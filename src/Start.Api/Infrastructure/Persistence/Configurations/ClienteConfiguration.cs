using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Start.Api.Domain.Entities;

namespace Start.Api.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.RazaoSocial)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.NomeFantasia)
            .HasMaxLength(150);

        builder.Property(c => c.Cnpj)
            .IsRequired()
            .HasMaxLength(14);

        // Índice único para evitar duplicidade de CNPJ
        builder.HasIndex(c => c.Cnpj)
            .IsUnique();

        builder.Property(c => c.CodigoAmazon)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(c => c.CodigoAmazon)
               .HasDatabaseName("IX_Clientes_CodigoAmazon");

        // Relacionamento 1:N com Contatos
        builder.HasMany(c => c.Contatos)
            .WithOne(ct => ct.Cliente)
            .HasForeignKey(ct => ct.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento 1:N com Usuarios
        builder.HasMany(c => c.Usuarios)
            .WithOne(u => u.Cliente)
            .HasForeignKey(u => u.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
