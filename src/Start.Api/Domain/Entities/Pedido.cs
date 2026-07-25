using Start.Api.Domain.Enums;

namespace Start.Api.Domain.Entities;

public class Pedido : BaseAuditableEntity
{
    public string NumeroPedido { get; private set; } = string.Empty;
    public string CodigoFornecedor { get; private set; } = string.Empty;
    public string LocalEntrega { get; private set; } = string.Empty;
    public DateTime? InicioPrazo { get; private set; }
    public DateTime? FimPrazo { get; private set; }
    public DateTime? DataPrevista { get; private set; }
    public DateTime DataImportacao { get; private set; }
    public StatusPedido StatusPedido { get; set; }

    // Vínculo opcional com a empresa Cliente do sistema
    public Guid? ClienteId { get; private set; }

    // Relacionamento com os itens do pedido
    private readonly List<ItemPedido> _itens = new();
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    // Construtor privado para o ORM (EF Core)
    private Pedido() { }

    // Construtor de Domínio
    public Pedido(
        string numeroPedido,
        string codigoFornecedor,
        string localEntrega,
        DateTime? inicioPrazo,
        DateTime? fimPrazo,
        DateTime? dataPrevista,
        Guid? clienteId = null)
    {
        Id = Guid.NewGuid();
        NumeroPedido = numeroPedido;
        CodigoFornecedor = codigoFornecedor;
        LocalEntrega = localEntrega;
        InicioPrazo = inicioPrazo;
        FimPrazo = fimPrazo;
        DataPrevista = dataPrevista;
        DataImportacao = DateTime.UtcNow;
        StatusPedido = StatusPedido.Analise;
        ClienteId = clienteId;
    }

    public void AdicionarItem(string asin, string ean, string modelo, string titulo, int qtdSolicitada, int qtdPrevista, decimal custoUnitario)
    {
        var item = new ItemPedido(Id, asin, ean, modelo, titulo, qtdSolicitada, qtdPrevista, custoUnitario);
        _itens.Add(item);
    }
}

public class ItemPedido
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string Asin { get; private set; } = string.Empty;
    public string Ean { get; private set; } = string.Empty;
    public string Modelo { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public int QuantidadeSolicitada { get; private set; }
    public int QuantidadePrevista { get; private set; }
    public decimal CustoUnitario { get; private set; }

    // Propriedade calculada de domínio
    public decimal ValorTotalPrevisto => QuantidadePrevista * CustoUnitario;

    private ItemPedido() { }

    public ItemPedido(
        Guid pedidoId,
        string asin,
        string ean,
        string modelo,
        string titulo,
        int quantidadeSolicitada,
        int quantidadePrevista,
        decimal custoUnitario)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        Asin = asin;
        Ean = ean;
        Modelo = modelo;
        Titulo = titulo;
        QuantidadeSolicitada = quantidadeSolicitada;
        QuantidadePrevista = quantidadePrevista;
        CustoUnitario = custoUnitario;
    }
}