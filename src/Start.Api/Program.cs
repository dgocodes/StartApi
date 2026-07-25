using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Start.Api.Endpoints;
using Start.Api.Infrastructure.Persistence;
using Start.Api.Infrastructure.Secutiry;
using Start.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Suporte a OpenAPI Nativo (.NET 9)
builder.Services.AddOpenApi();

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

// 2. Injeção de Dependência dos Serviços de Segurança
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ExcelPedidoAmazonReader>();

builder.Services.AddHttpClient("BrasilApi", client =>
{
    client.BaseAddress = new Uri("https://brasilapi.com.br/api/cnpj/v1/");
    client.Timeout = TimeSpan.FromSeconds(10);

    client.DefaultRequestHeaders.Add("User-Agent", "StartApi/1.0 (seuemail@dominio.com)");
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Origem do Vite/React
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Importante se usar cookies ou credentials
    });
});

// 3. Configuração do DbContext (In-Memory)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("DatabaseInMemoryDb"));

// 4. Configuração da Autenticação JWT
var secretKey = builder.Configuration["Jwt:SecretKey"]
    ?? "MinhaChaveSecretaMuitoSeguraParaGerarTokensJwtCom32BitsOuMais!";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// 5. Middleware e Interface do Scalar em Desenvolvimento
if (app.Environment.IsDevelopment())
{
    // Expõe o JSON do OpenAPI (/openapi/v1.json)
    app.MapOpenApi();

    // Expõe a UI do Scalar no endereço /scalar/v1
    app.MapScalarApiReference();

    // Data Seed no ambiente Dev
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
    await DbInitializer.SeedAsync(dbContext, hasher);
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapUsuarioEndpoints();
app.MapClienteEndpoints();
app.MapPedidoEndpoints();

app.Run();

