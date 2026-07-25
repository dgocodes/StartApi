using Microsoft.EntityFrameworkCore;
using Start.Api.Domain.Entities;
using Start.Api.DTOs;
using Start.Api.Infrastructure.Persistence;
using Start.Api.Services;

namespace Start.Api.Endpoints;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pedidos")
                       .WithTags("Pedidos");
        //.RequireAuthorization(); // Exige autenticação por padrão

        _ = group.MapPost("/importar-excel", async (IFormFile file,
                                                    ApplicationDbContext context,
                                                    ExcelPedidoAmazonReader excelPedidoAmazonReader,
                                                    CancellationToken cancellationToken) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest(new { message = "Selecione uma planilha válida." });

            var pedidos = excelPedidoAmazonReader.Ler(file);

            if (pedidos.Count == 0)
            {
                return Results.BadRequest("Nenhum pedido disponivel pra importação");
            }

            // Consulta única dos pedidos existentes
            var numerosPedidos = pedidos
                .Select(x => x.NumeroPedido)
                .Distinct()
                .ToList();

            var pedidosExistentes = await context.Pedidos
                .AsNoTracking()
                .Where(x => numerosPedidos.Contains(x.NumeroPedido))
                .Select(x => x.NumeroPedido)
                .ToHashSetAsync(cancellationToken);

            // Consulta única dos clientes
            var codigosClientes = pedidos
                .Select(x => x.CodigoFornecedor)
                .Distinct()
                .ToList();

            var clientes = await context.Clientes
                .AsNoTracking()
                .Where(x => codigosClientes.Contains(x.CodigoAmazon))
                .ToDictionaryAsync(
                    x => x.CodigoAmazon,
                    cancellationToken);

            // Salva no Banco de Dados (exemplo de persistência)
            var pedidosCriados = new List<string>();

            //await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            foreach (var dto in pedidos)
            {
                if (pedidosExistentes.Contains(dto.NumeroPedido))
                    continue;

                if (!clientes.TryGetValue(dto.CodigoFornecedor, out var cliente))
                {
                    //await transaction.RollbackAsync(cancellationToken);

                    return Results.BadRequest(new { message = $"Cliente com código '{dto.CodigoFornecedor}' não encontrado." });
                }

                var pedido = new Pedido(
                    dto.NumeroPedido,
                    dto.CodigoFornecedor,
                    dto.LocalEntrega,
                    dto.InicioPrazo,
                    dto.FimPrazo,
                    dto.DataPrevista,
                    cliente.Id);

                foreach (var item in dto.Itens)
                {
                    pedido.AdicionarItem(
                        item.Asin,
                        item.Ean,
                        item.Modelo,
                        item.Titulo,
                        item.QuantidadeSolicitada,
                        item.QuantidadePrevista,
                        item.CustoUnitario);
                }

                context.Pedidos.Add(pedido);
                pedidosCriados.Add(dto.NumeroPedido);
            }

            await context.SaveChangesAsync(cancellationToken);
            //await transaction.CommitAsync(cancellationToken);

            return Results.Ok(new ResultadoImportacaoResponse(
                TotalPedidosProcessados: pedidos.Count,
                PedidosCriados: pedidosCriados
            ));

        }).DisableAntiforgery();
    }   
}