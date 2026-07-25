using System.Security.Claims;
using Start.Api.Domain.Enums;
using Start.Api.Infrastructure.Persistence;
using Start.Api.Infrastructure.Secutiry;
using Microsoft.EntityFrameworkCore;
using Start.Api.Domain.Entities;
using Start.Api.DTOs;

namespace Start.Api.Endpoints;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/usuarios")
                       .WithTags("Usuários")
                       .RequireAuthorization(); // Exige autenticação por padrão

        // POST /api/usuarios - Somente Admin cria novos usuários
        group.MapPost("/", async (
            CreateUsuarioRequest request,
            ApplicationDbContext dbContext,
            IPasswordHasherService passwordHasher,
            ClaimsPrincipal user) =>
        {
            // Validações da Regra de Negócio: CodigoCliente x Perfil
            if (request.Perfil == PerfilUsuario.Cliente)
            {
                if (!request.ClienteId.HasValue)
                {
                    return Results.BadRequest(new { mensagem = "Para o perfil 'Cliente', o campo 'ClienteId' é obrigatório." });
                }

                var clienteExiste = await dbContext.Clientes.AnyAsync(c => c.Id == request.ClienteId.Value);
                if (!clienteExiste)
                {
                    return Results.BadRequest(new { mensagem = "O cliente informado não existe na base de dados." });
                }
            }
            else
            {
                // Admin e Funcionario não podem ter vínculo com cliente
                if (request.ClienteId.HasValue)
                {
                    return Results.BadRequest(new { mensagem = "Usuários Admin e Funcionário não devem possuir um 'ClienteId'." });
                }
            }

            // Verifica duplicidade de E-mail
            var emailJaCadastrado = await dbContext.Usuarios.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (emailJaCadastrado)
            {
                return Results.Conflict(new { mensagem = "Já existe um usuário cadastrado com este e-mail." });
            }

            var usuarioLogado = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Sistema";

            var novoUsuario = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                SenhaHash = passwordHasher.HashPassword(request.Senha),
                Perfil = request.Perfil,
                ClienteId = request.ClienteId,
                CriadoPor = usuarioLogado
            };

            await dbContext.Usuarios.AddAsync(novoUsuario);
            await dbContext.SaveChangesAsync();

            var response = new UsuarioResponse(
                novoUsuario.Id,
                novoUsuario.Nome,
                novoUsuario.Email,
                novoUsuario.Perfil.ToString(),
                novoUsuario.ClienteId,
                novoUsuario.DataCriacao,
                novoUsuario.SenhaTemporaria
            );

            return Results.Created($"/api/usuarios/{novoUsuario.Id}", response);
        })
        .RequireAuthorization(policy => policy.RequireRole(PerfilUsuario.Admin.ToString())) // Apenas Admin
        .WithName("CriarUsuario")
        .Produces<UsuarioResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        // GET /api/usuarios - Lista os usuários
        group.MapGet("/", async (ApplicationDbContext dbContext) =>
        {
            var usuarios = await dbContext.Usuarios
                .Select(u => new UsuarioResponse(
                    u.Id,
                    u.Nome,
                    u.Email,
                    u.Perfil.ToString(),
                    u.ClienteId,
                    u.DataCriacao,
                    u.SenhaTemporaria
                ))
                .ToListAsync();

            return Results.Ok(usuarios);
        })
        .RequireAuthorization(policy => policy.RequireRole(PerfilUsuario.Admin.ToString(), PerfilUsuario.Funcionario.ToString()))
        .WithName("ListarUsuarios")
        .Produces<List<UsuarioResponse>>(StatusCodes.Status200OK);
    }
}