using Start.Api.Domain.Entities;
using Start.Api.Domain.Enums;
using Start.Api.Infrastructure.Secutiry;
using Microsoft.EntityFrameworkCore;

namespace Start.Api.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasherService passwordHasher)
    {
        // Garante que o banco seja criado (no caso do In-Memory, inicializa a estrutura)
        await context.Database.EnsureCreatedAsync();

        // Se já existirem usuários, o seed não precisa rodar novamente
        if (await context.Usuarios.AnyAsync())
            return;

        // 1. Criar Cliente (Empresa PJ)
        var clienteEmpresa = new Cliente
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            RazaoSocial = "Tech Solutions Ltda",
            NomeFantasia = "Tech Solutions",
            Cnpj = "12345678000195",
            CriadoPor = "SystemSeed",
            CodigoAmazon = "DMTP8"
        };

        // 2. Criar Contatos para a Empresa
        var contatos = new List<Contato>
        {
            new Contato
            {
                Id = Guid.NewGuid(),
                Nome = "Carlos Financeiro",
                Email = "financeiro@techsolutions.com",
                Telefone = "(11) 98888-1111",
                Setor = SetorContato.Financeiro,
                ClienteId = clienteEmpresa.Id,
                CriadoPor = "SystemSeed"
            },
            new Contato
            {
                Id = Guid.NewGuid(),
                Nome = "Mariana Comercial",
                Email = "comercial@techsolutions.com",
                Telefone = "(11) 98888-2222",
                Setor = SetorContato.Comercial,
                ClienteId = clienteEmpresa.Id,
                CriadoPor = "SystemSeed"
            },
            new Contato
            {
                Id = Guid.NewGuid(),
                Nome = "Suporte Geral",
                Email = "contato@techsolutions.com",
                Telefone = "(11) 3333-4444",
                Setor = SetorContato.Geral,
                ClienteId = clienteEmpresa.Id,
                CriadoPor = "SystemSeed"
            }
        };

        clienteEmpresa.Contatos = contatos;
        await context.Clientes.AddAsync(clienteEmpresa);

        var senhaPadraoHash = passwordHasher.HashPassword("Senha@123");

        // 3. Criar Usuários para cada Perfil
        var usuarios = new List<Usuario>
        {
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = "Administrador Geral",
                Email = "admin@sistema.com",
                SenhaHash = senhaPadraoHash,
                Perfil = PerfilUsuario.Admin,
                ClienteId = null, // Admin não possui vínculo obrigatório
                CriadoPor = "SystemSeed",
                SenhaTemporaria = false 
            },
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = "Funcionário Operacional",
                Email = "funcionario@sistema.com",
                SenhaHash = senhaPadraoHash,
                Perfil = PerfilUsuario.Funcionario,
                ClienteId = null, // Funcionário não possui vínculo obrigatório
                CriadoPor = "SystemSeed"
            },
            new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = "Cliente Tech Solutions",
                Email = "usuario.cliente@techsolutions.com",
                SenhaHash = senhaPadraoHash,
                Perfil = PerfilUsuario.Cliente,
                ClienteId = clienteEmpresa.Id, // Obrigatoriedade do Código do Cliente
                CriadoPor = "SystemSeed"
            }
        };

        await context.Usuarios.AddRangeAsync(usuarios);
        await context.SaveChangesAsync();
    }
}
