using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Domain.DTOs;
using TodoApp.Domain.Models;

namespace TodoApp.Api.Endpoints
{
    public static class TodoEndpoints
    {
        public static void MapTodoEndpoints(this IEndpointRouteBuilder app)
        {
            // Cria um grupo de rotas para organizar o Swagger e as URLs base
            var group = app.MapGroup("/api/todo").WithTags("Todo Items");

            // Rota: GET /api/todo?status=...&dataVencimento=... (Listar e Filtrar)
            group.MapGet("/", async ([FromServices] ITodoService service, [FromQuery] TodoStatus? status, [FromQuery] DateTime? dataVencimento) =>
            {
                var items = await service.GetAllAsync(status, dataVencimento);
                return Results.Ok(items);
            })
            .WithOpenApi();

            // Rota: GET /api/todo/{id} (Buscar por ID)
            group.MapGet("/{id}", async ([FromServices] ITodoService service, int id) =>
            {
                var item = await service.GetByIdAsync(id);

                // Se o item for nulo, retorna 404 com detalhes do problema
                return item is not null
                    ? Results.Ok(item)
                    : Results.NotFound(new
                    {
                        Status = 404,
                        Title = "Recurso Não Encontrado",
                        Detail = $"Tarefa com ID {id} não encontrada."
                    });
            })
            .WithOpenApi();

            // Rota: POST /api/todo (Criar)
            group.MapPost("/", async ([FromServices] ITodoService service, CreateTodoDto todoDto) =>
            {                
                var item = await service.CreateAsync(todoDto);
                
                return Results.Created($"/api/todo/{item.Id}", item);
            })
            .WithOpenApi();

            // Rota: PUT /api/todo/{id} (Atualizar)
            group.MapPut("/{id}", async ([FromServices] ITodoService service, int id, UpdateTodoDto todoDto) =>
            {
                try
                {
                    await service.UpdateAsync(id, todoDto);
                    return Results.NoContent(); // Retorna 204 NoContent (Sucesso sem corpo)
                }
                catch (KeyNotFoundException ex)
                {                    
                    return Results.NotFound(new
                    {
                        Status = 404,
                        Title = "Recurso Não Encontrado",
                        Detail = ex.Message // <--- Usando a mensagem da exceção do TodoService
                    });
                }
            })
            .WithOpenApi();

            // Rota: DELETE /api/todo/{id} (Remover)
            group.MapDelete("/{id}", async ([FromServices] ITodoService service, int id) =>
            {
                try
                {
                    await service.DeleteAsync(id);
                    return Results.NoContent(); // Retorna 204 NoContent
                }
                catch (KeyNotFoundException ex)
                {                    
                    return Results.NotFound(new
                    {
                        Status = 404,
                        Title = "Recurso Não Encontrado",
                        Detail = ex.Message // <--- Usando a mensagem da exceção do TodoService
                    });
                }
            })
            .WithOpenApi();
        }
    }
}