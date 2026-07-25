using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Start.Api.Domain.Entities;

namespace Start.Api.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.NumeroPedido)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.CodigoFornecedor)
            .HasMaxLength(50);

        builder.Property(p => p.LocalEntrega)
            .HasMaxLength(150);

        builder.Property(u => u.StatusPedido)
            .IsRequired()
            .HasConversion<int>();

        // Relacionamento de 1 para N com Itens
        builder.HasMany(p => p.Itens)
            .WithOne()
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Acesso ao backing field da coleção privada
        builder.Navigation(p => p.Itens)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ItemPedidoMap : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Asin).HasMaxLength(50);
        builder.Property(i => i.Ean).HasMaxLength(50);
        builder.Property(i => i.Modelo).HasMaxLength(100);
        builder.Property(i => i.Titulo).HasMaxLength(500).IsRequired();

        builder.Property(i => i.CustoUnitario)
            .HasPrecision(18, 2);
    }
}
