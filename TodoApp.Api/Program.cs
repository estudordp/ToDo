using TodoApp.Application.Services.Interfaces;
using TodoApp.Application.Services;
using TodoApp.Api.Endpoints;
using TodoApp.Infra.Data;
using TodoApp.Infra.Repositories;
using TodoApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);

// Crie a conexão em memória. É CRUCIAL que essa conexão seja mantida aberta
// durante toda a vida da aplicação, senão o DB é apagado.
var connection = new SqliteConnection("DataSource=:memory:");
connection.Open(); // Abre a conexão e a mantém aberta!

// ** 1. Configuração do DB (Infra) **
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Usa a conexão aberta que definimos acima
    options.UseSqlite(connection);
});


// ** 2. Configuração de Injeção de Dependência (Unit of Work e Services) **
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITodoService, TodoService>();

// ** 3. Configuração da API (Swagger/Minimal) **
// Não precisamos de AddControllers()
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --------------------------------------------------------
// Configuração do Serializador JSON para Enums
// --------------------------------------------------------
builder.Services.Configure<JsonOptions>(options =>
{
    // Adiciona o conversor que força a serialização e desserialização
    // dos Enums pelo nome da string, e não pelo valor inteiro.
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();


// ** 4. Configuração do Pipeline **
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ** 5. Mapeamento das Minimal APIs **
app.MapTodoEndpoints(); // Chama a função de extensão

// --------------------------------------------------------
// Criação da Tabela (EnsureCreated)
// --------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Cria o schema (as tabelas) se elas não existirem
    // Isso é o que cria a tabela 'TodoItems'
    db.Database.EnsureCreated();
}

app.Run();