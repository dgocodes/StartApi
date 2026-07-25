using System.Security.Claims;
using Start.Api.Domain.Entities;
using Start.Api.Domain.Enums;
using Start.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Start.Api.DTOs;

namespace Start.Api.Endpoints;

public static class ClienteEndpoints
{
    public static void MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clientes")
                       .WithTags("Clientes (PJ)")
                       .RequireAuthorization();

        // 1. POST /api/clientes - Criar novo cliente PJ com N contatos
        group.MapPost("/", async (
            CreateClienteRequest request,
            ApplicationDbContext dbContext,
            ClaimsPrincipal user) =>
        {
            var cnpjJaExiste = await dbContext.Clientes.AnyAsync(c => c.Cnpj == request.Cnpj);
            if (cnpjJaExiste)
            {
                return Results.Conflict(new { mensagem = "Já existe um cliente cadastrado com este CNPJ." });
            }

            var usuarioLogado = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Sistema";

            var cliente = new Cliente
            {
                RazaoSocial = request.RazaoSocial,
                NomeFantasia = request.NomeFantasia,
                Cnpj = request.Cnpj,
                CodigoAmazon = request.CodigoAmazon,
                CriadoPor = usuarioLogado,
                Contatos = request.Contatos?.Select(ct => new Contato
                {
                    Nome = ct.Nome,
                    Email = ct.Email,
                    Telefone = ct.Telefone,
                    Setor = ct.Setor,
                    CriadoPor = usuarioLogado
                }).ToList() ?? []
            };

            await dbContext.Clientes.AddAsync(cliente);
            await dbContext.SaveChangesAsync();

            var response = MapearParaResponse(cliente);

            return Results.Created($"/api/clientes/{cliente.Id}", response);
        })
        .RequireAuthorization(policy => policy.RequireRole(PerfilUsuario.Admin.ToString(), PerfilUsuario.Funcionario.ToString()))
        .WithName("CriarCliente")
        .Produces<ClienteResponse>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);

        // 2. GET /api/clientes - Listar clientes
        group.MapGet("/", async (
            ApplicationDbContext dbContext,
            ClaimsPrincipal user) =>
        {
            var role = user.FindFirstValue(ClaimTypes.Role);

            var query = dbContext.Clientes
                .Include(c => c.Contatos)
                .AsQueryable();

            // Regra de perfil: Se o usuário logado for 'Cliente', ele só enxerga o SEU próprio cadastro
            if (role == PerfilUsuario.Cliente.ToString())
            {
                var codigoClienteClaim = user.FindFirstValue("CodigoCliente");
                if (Guid.TryParse(codigoClienteClaim, out var clienteId))
                {
                    query = query.Where(c => c.Id == clienteId);
                }
                else
                {
                    return Results.Ok(new List<ClienteResponse>());
                }
            }

            var clientes = await query.ToListAsync();
            var response = clientes.Select(MapearParaResponse).ToList();

            return Results.Ok(response);
        })
        .WithName("ListarClientes")
        .Produces<List<ClienteResponse>>(StatusCodes.Status200OK);

        // 3. GET /api/clientes/{id} - Obter cliente por ID
        group.MapGet("/{id:guid}", async (
            Guid id,
            ApplicationDbContext dbContext) =>
        {
            var cliente = await dbContext.Clientes
                .Include(c => c.Contatos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente is null)
                return Results.NotFound(new { mensagem = "Cliente não encontrado." });

            return Results.Ok(MapearParaResponse(cliente));
        })
        .WithName("ObterClientePorId")
        .Produces<ClienteResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // 4. DELETE /api/clientes/{id} - Soft Delete (Exclusão Lógica)
        group.MapDelete("/{id:guid}", async (
            Guid id,
            ApplicationDbContext dbContext,
            ClaimsPrincipal user) =>
        {
            var cliente = await dbContext.Clientes.FirstOrDefaultAsync(c => c.Id == id);

            if (cliente is null)
                return Results.NotFound(new { mensagem = "Cliente não encontrado." });

            var usuarioLogado = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Sistema";

            // Preenchemos quem executou a exclusão
            cliente.ExcluidoPor = usuarioLogado;

            // Ao chamar o Remove, o interceptador do SaveChangesAsync altera para Modified, 
            // marcando IsDeleted = true e DataExclusao = DateTime.UtcNow
            dbContext.Clientes.Remove(cliente);
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole(PerfilUsuario.Admin.ToString()))
        .WithName("ExcluirCliente")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/cnpj/{cnpj}", async (string cnpj, IHttpClientFactory httpClientFactory) =>
        {
            // Limpa o CNPJ mantendo apenas números
            var cnpjLimpo = new string([.. cnpj.Where(char.IsDigit)]);

            if (cnpjLimpo.Length != 14)
            {
                return Results.BadRequest(new { mensagem = "CNPJ inválido. O CNPJ deve conter 14 dígitos." });
            }

            var client = httpClientFactory.CreateClient("BrasilApi");

            try
            {
                var response = await client.GetAsync(cnpjLimpo);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return Results.NotFound(new { mensagem = "CNPJ não encontrado na base da BrasilAPI." });
                }

                if (!response.IsSuccessStatusCode)
                {
                    return Results.Problem("Falha ao comunicar com o serviço de consulta de CNPJ.");
                }

                var dadosEmpresa = await response.Content.ReadFromJsonAsync<BrasilApiCnpjResponse>();

                return Results.Ok(dadosEmpresa);
            }
            catch (TaskCanceledException)
            {
                return Results.Problem("O tempo de resposta do serviço de CNPJ expirou (Timeout).");
            }
            catch (Exception ex)
            {
                return Results.Problem($"Erro ao processar consulta: {ex.Message}");
            }
        })
        .WithName("ConsultarCnpjBrasilApi")
        .Produces<BrasilApiCnpjResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError);
    }

    private static ClienteResponse MapearParaResponse(Cliente cliente)
    {
        return new ClienteResponse(
            cliente.Id,
            cliente.RazaoSocial,
            cliente.NomeFantasia,
            cliente.Cnpj,
            cliente.CodigoAmazon,
            cliente.DataCriacao,
            [.. cliente.Contatos.Select(ct => new ContatoResponse(
                ct.Id,
                ct.Nome,
                ct.Email,
                ct.Telefone,
                ct.Setor.ToString()
            ))]
        );
    }
}