using System.ComponentModel.DataAnnotations;

namespace Start.Api.DTOs;

public record CreateClienteRequest(
    [Required(ErrorMessage = "A Razão Social é obrigatória.")]
    string RazaoSocial,

    string NomeFantasia,

    [Required(ErrorMessage = "O CNPJ é obrigatório.")]
    [StringLength(14, MinimumLength = 14, ErrorMessage = "O CNPJ deve ter exatamente 14 dígitos.")]
    string Cnpj,

    List<CreateContatoRequest> Contatos
);

public record ClienteResponse(
    Guid Id,
    string RazaoSocial,
    string NomeFantasia,
    string Cnpj,
    DateTime DataCriacao,
    List<ContatoResponse> Contatos
);


