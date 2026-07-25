using System.Globalization;
using ClosedXML.Excel;
using Start.Api.Domain.Entities;
using Start.Api.DTOs;
using Start.Api.Infrastructure.Persistence;

namespace Start.Api.Endpoints;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pedidos")
                       .WithTags("Pedidos");
                       //.RequireAuthorization(); // Exige autenticação por padrão

        group.MapPost("/importar-excel", async (IFormFile file, ApplicationDbContext context) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest(new { message = "Selecione uma planilha válida." });

            var culturaBR = new CultureInfo("pt-BR");
            var linhas = new List<LinhaPlanilhaTemp>();

            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();
            var rows = worksheet?.RangeUsed()?.RowsUsed()?.Skip(1); 

            if(rows == null)
                return Results.BadRequest(new { message = "A planilha está vazia ou não possui dados." });  

            foreach (var row in rows)
            {
                var numeroPedido = row.Cell(1).GetString().Trim();
                if (string.IsNullOrEmpty(numeroPedido)) continue;

                linhas.Add(new LinhaPlanilhaTemp
                {
                    NumeroPedido = numeroPedido,
                    Fornecedor = row.Cell(2).GetString().Trim(),
                    LocalEntrega = row.Cell(3).GetString().Trim(),
                    Asin = row.Cell(4).GetString().Trim(),
                    Ean = row.Cell(5).GetString().Trim(),
                    Modelo = row.Cell(7).GetString().Trim(),
                    Titulo = row.Cell(8).GetString().Trim(),
                    InicioPrazo = TryParseDate(row.Cell(11).GetString()),
                    FimPrazo = TryParseDate(row.Cell(12).GetString()),
                    DataPrevista = TryParseDate(row.Cell(13).GetString()),
                    QtdSolicitada = row.Cell(14).GetValue<int>(),
                    QtdPrevista = row.Cell(15).GetValue<int>(),
                    CustoUnitario = row.Cell(16).GetValue<decimal>()
                });
            }

            // AGRUPAMENTO: Transforma a lista flat em Pedidos com seus Itens
            var pedidosAgrupados = linhas
                .GroupBy(l => l.NumeroPedido)
                .Select(g => new PedidoPlanilhaAmazonRequest(
                    NumeroPedido: g.Key,
                    CodigoFornecedor: g.First().Fornecedor,
                    LocalEntrega: g.First().LocalEntrega,
                    InicioPrazo: g.First().InicioPrazo,
                    FimPrazo: g.First().FimPrazo,
                    DataPrevista: g.First().DataPrevista,
                    Itens: g.Select(i => new ItemPedidoPlanilhaAmazonRequest(
                        Asin: i.Asin,
                        Ean: i.Ean,
                        Modelo: i.Modelo,
                        Titulo: i.Titulo,
                        QuantidadeSolicitada: i.QtdSolicitada,
                        QuantidadePrevista: i.QtdPrevista,
                        CustoUnitario: i.CustoUnitario
                    )).ToList()
                )).ToList();

            // Salva no Banco de Dados (exemplo de persistência)
            var pedidosCriados = new List<string>();
            foreach (var dto in pedidosAgrupados)
            {
                var novoPedido = new Pedido(
                    dto.NumeroPedido,
                    dto.CodigoFornecedor,
                    dto.LocalEntrega,
                    dto.InicioPrazo,
                    dto.FimPrazo,
                    dto.DataPrevista,
                    Guid.NewGuid());

                foreach (var item in dto.Itens)
                {
                    novoPedido.AdicionarItem(
                       item.Asin,
                       item.Ean,
                       item.Modelo,
                       item.Titulo,
                       item.QuantidadeSolicitada,
                       item.QuantidadePrevista,
                       item.CustoUnitario
                   );
                }                

                context.Pedidos.Add(novoPedido);
                pedidosCriados.Add(dto.NumeroPedido);
            }

            await context.SaveChangesAsync();

            return Results.Ok(new ResultadoImportacaoResponse(
                TotalPedidosProcessados: pedidosAgrupados.Count,
                TotalItensProcessados: linhas.Count,
                PedidosCriados: pedidosCriados
            ));

        }).DisableAntiforgery();
    }

    static DateTime? TryParseDate(string value)
    {
        if (DateTime.TryParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        return null;
    }

    internal class LinhaPlanilhaTemp
    {
        public string NumeroPedido { get; set; } = string.Empty;
        public string Fornecedor { get; set; } = string.Empty;
        public string LocalEntrega { get; set; } = string.Empty;
        public string Asin { get; set; } = string.Empty;
        public string Ean { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public DateTime? InicioPrazo { get; set; }
        public DateTime? FimPrazo { get; set; }
        public DateTime? DataPrevista { get; set; }
        public int QtdSolicitada { get; set; }
        public int QtdPrevista { get; set; }
        public decimal CustoUnitario { get; set; }
    }
}