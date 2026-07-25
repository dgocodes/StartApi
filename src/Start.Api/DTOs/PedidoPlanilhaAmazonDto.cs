namespace Start.Api.DTOs;

public record ItemPedidoPlanilhaAmazonRequest(
    string Asin,
    string Ean,
    string Modelo,
    string Titulo,
    int QuantidadeSolicitada,
    int QuantidadePrevista,
    decimal CustoUnitario
);

public record PedidoPlanilhaAmazonRequest(
    string NumeroPedido,
    string CodigoFornecedor,
    string LocalEntrega,
    DateTime? InicioPrazo,
    DateTime? FimPrazo,
    DateTime? DataPrevista,
    List<ItemPedidoPlanilhaAmazonRequest> Itens
);

public record ResultadoImportacaoResponse(
    int TotalPedidosProcessados,
    int TotalItensProcessados,
    List<string> PedidosCriados
);