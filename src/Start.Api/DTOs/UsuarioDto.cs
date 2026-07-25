using System.ComponentModel.DataAnnotations;
using Start.Api.Domain.Enums;

namespace Start.Api.DTOs;

public record CreateUsuarioRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    string Email,

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
    string Senha,

    [Required(ErrorMessage = "O perfil é obrigatório.")]
    PerfilUsuario Perfil,

    // Obrigatório APENAS se Perfil == PerfilUsuario.Cliente
    Guid? ClienteId
);

public record UsuarioResponse(
    Guid Id,
    string Nome,
    string Email,
    string Perfil,
    Guid? CodigoCliente,
    DateTime DataCriacao,
    bool SenhaTemporaria
);