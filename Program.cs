using Microsoft.EntityFrameworkCore;
using MinimalAPI.Infraestrutura.Db;
using MinimalApi.DTOS;

var builder = WebApplication.CreateBuilder(args);

// Configuração correta do DbContext
builder.Services.AddDbContext<DbContexto>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("mysql");

    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    );
});

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "adm@teste.com" && loginDTO.Senha == "123456")
    {
        return Results.Ok("Login com sucesso");
    }
    else
    {
        return Results.Unauthorized();        
    }
});

app.Run();
