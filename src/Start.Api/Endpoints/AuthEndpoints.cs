using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Start.Api.DTOs;
using Start.Api.Infrastructure.Persistence;
using Start.Api.Infrastructure.Secutiry;

namespace Start.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Autenticação");

        // 1. POST /api/auth/login
        group.MapPost("/login", async (
            LoginRequest request,
            ApplicationDbContext dbContext,
            IPasswordHasherService passwordHasher,
            ITokenService tokenService) =>
        {
            var usuario = await dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (usuario is null || !passwordHasher.VerifyPassword(request.Senha, usuario.SenhaHash))
            {
                return Results.Unauthorized();
            }

            // Gera novos Tokens
            var token = tokenService.GenerateToken(usuario);
            var refreshToken = tokenService.GenerateRefreshToken();

            // Salva Refresh Token no Usuário (válido por 7 dias)
            usuario.RefreshToken = refreshToken;
            usuario.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await dbContext.SaveChangesAsync();

            var response = new LoginResponse(
                Token: token,
                RefreshToken: refreshToken,
                Nome: usuario.Nome,
                Email: usuario.Email,
                Perfil: usuario.Perfil.ToString(),
                CodigoCliente: usuario.ClienteId,
                usuario.SenhaTemporaria
            );

            return Results.Ok(response);
        })
        .WithName("Login")
        .Produces<LoginResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        // 2. POST /api/auth/refresh - Renova o Token JWT expirado
        group.MapPost("/refresh", async (
            RefreshTokenRequest request,
            ApplicationDbContext dbContext,
            ITokenService tokenService) =>
        {
            var usuario = await dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

            // Valida se o usuário existe, se o token bate e se não expirou
            if (usuario is null ||
                usuario.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Results.BadRequest(new { mensagem = "Refresh Token inválido ou expirado." });
            }

            // Gera novo par de tokens (Rotação de Refresh Token)
            var newAccessToken = tokenService.GenerateToken(usuario);
            var newRefreshToken = tokenService.GenerateRefreshToken();

            usuario.RefreshToken = newRefreshToken;
            usuario.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await dbContext.SaveChangesAsync();

            var response = new LoginResponse(
                Token: newAccessToken,
                RefreshToken: newRefreshToken,
                Nome: usuario.Nome,
                Email: usuario.Email,
                Perfil: usuario.Perfil.ToString(),
                CodigoCliente: usuario.ClienteId,
                usuario.SenhaTemporaria
            );

            return Results.Ok(response);
        })
        .WithName("RefreshToken")
        .Produces<LoginResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        // 3. POST /api/auth/revoke - Invalida o Refresh Token (Logout)
        group.MapPost("/revoke", async (
            ApplicationDbContext dbContext,
            ClaimsPrincipal user) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Results.Unauthorized();

            var usuario = await dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == Guid.Parse(userId));
            if (usuario is null) return Results.NotFound();

            // Zera o Refresh Token
            usuario.RefreshToken = null;
            usuario.RefreshTokenExpiryTime = null;
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName("RevogarToken")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status401Unauthorized);


        app.MapPost("/api/auth/alterar-senha", async (
            AlterarSenhaRequest request,
            ClaimsPrincipal user,
            ApplicationDbContext context,
            IPasswordHasherService passwordHasher) =>
        {
            // 1. Extrai o ID do usuário a partir do Token JWT
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
            {
                return Results.Unauthorized();
            }
        
            // 2. Busca o usuário no banco de dados
            var usuario = await context.Usuarios.FindAsync(userGuid);
            if (usuario == null)
            {
                return Results.NotFound(new { message = "Usuário não encontrado." });
            }
        
            // 3. Atualiza a senha e desativa a flag de senha temporária
            usuario.SenhaHash = passwordHasher.HashPassword(request.NovaSenha);
            usuario.SenhaTemporaria = false;
        
            await context.SaveChangesAsync();
        
            return Results.Ok(new { message = "Senha alterada com sucesso!" });
        })
        .RequireAuthorization() 
        .WithTags("Auth");
    }
}