using ClosedXML.Excel;
using Start.Api.DTOs;

namespace Start.Api.Services;

public class ExcelPedidoAmazonReader
{
    public List<PedidoPlanilhaAmazonRequest> Ler(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var workbook = new XLWorkbook(stream);

        var worksheet = workbook.Worksheet(1);

        if (worksheet is null)
            return [];

        var range = worksheet.RangeUsed();

        if (range is null)
            return [];

        var linhas = new List<LinhaPlanilhaTemp>();

        foreach (var row in range.RowsUsed().Skip(1))
        {
            var numeroPedido = row.Cell(1).GetString().Trim();

            if (string.IsNullOrWhiteSpace(numeroPedido))
                continue;

            linhas.Add(new LinhaPlanilhaTemp(
                NumeroPedido: numeroPedido,
                Fornecedor: row.Cell(2).GetString().Trim(),
                LocalEntrega: row.Cell(3).GetString().Trim(),
                Asin: row.Cell(4).GetString().Trim(),
                Ean: row.Cell(5).GetString().Trim(),
                Modelo: row.Cell(7).GetString().Trim(),
                Titulo: row.Cell(8).GetString().Trim(),
                InicioPrazo: LerData(row.Cell(11)),
                FimPrazo: LerData(row.Cell(12)),
                DataPrevista: LerData(row.Cell(13)),
                QtdSolicitada: LerInteiro(row.Cell(14)),
                QtdPrevista: LerInteiro(row.Cell(15)),
                CustoUnitario: LerDecimal(row.Cell(16))
            ));
        }

        return linhas
            .GroupBy(x => x.NumeroPedido)
            .Select(g =>
            {
                var primeiro = g.First();

                return new PedidoPlanilhaAmazonRequest(
                    NumeroPedido: primeiro.NumeroPedido,
                    CodigoFornecedor: primeiro.Fornecedor,
                    LocalEntrega: primeiro.LocalEntrega,
                    InicioPrazo: primeiro.InicioPrazo,
                    FimPrazo: primeiro.FimPrazo,
                    DataPrevista: primeiro.DataPrevista,

                    Itens: g.Select(i =>
                        new ItemPedidoPlanilhaAmazonRequest(
                            Asin: i.Asin,
                            Ean: i.Ean,
                            Modelo: i.Modelo,
                            Titulo: i.Titulo,
                            QuantidadeSolicitada: i.QtdSolicitada,
                            QuantidadePrevista: i.QtdPrevista,
                            CustoUnitario: i.CustoUnitario
                        )).ToList()
                );
            })
            .ToList();
    }

    private static DateTime? LerData(IXLCell cell)
    {
        if (cell.IsEmpty())
            return null;

        if (cell.TryGetValue<DateTime>(out var data))
            return data;

        if (DateTime.TryParse(cell.GetString(), out data))
            return data;

        return null;
    }

    private static int LerInteiro(IXLCell cell)
    {
        if (cell.TryGetValue<int>(out var valor))
            return valor;

        if (int.TryParse(cell.GetString(), out valor))
            return valor;

        return 0;
    }

    private static decimal LerDecimal(IXLCell cell)
    {
        if (cell.TryGetValue<decimal>(out var valor))
            return valor;

        if (decimal.TryParse(cell.GetString(), out valor))
            return valor;

        return 0;
    }
}