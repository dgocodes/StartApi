using System.ComponentModel.DataAnnotations;
using Start.Api.Domain.Enums;

namespace Start.Api.DTOs;

public record CreateContatoRequest(
    [Required(ErrorMessage = "O nome do contato é obrigatório.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail do contato é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    string Email,

    string Telefone,

    [Required(ErrorMessage = "O setor é obrigatório.")]
    SetorContato Setor
);

public record ContatoResponse(
    Guid Id,
    string Nome,
    string Email,
    string Telefone,
    string Setor
);
