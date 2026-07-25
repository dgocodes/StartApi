namespace Start.Api.DTOs;

public record LinhaPlanilhaTemp(
    string NumeroPedido,
    string Fornecedor,
    string LocalEntrega,
    string Asin,
    string Ean,
    string Modelo,
    string Titulo,
    DateTime? InicioPrazo,
    DateTime? FimPrazo,
    DateTime? DataPrevista,
    int QtdSolicitada,
    int QtdPrevista,
    decimal CustoUnitario
);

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
    List<string> PedidosCriados
);