using TodoApp.Domain.DTOs;
using TodoApp.Domain.Models;

namespace TodoApp.Application.Services.Interfaces
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoItemDto>> GetAllAsync(TodoStatus? status, DateTime? dataVencimento);
        Task<TodoItemDto?> GetByIdAsync(int id);
        Task<TodoItemDto> CreateAsync(CreateTodoDto todoDto);
        Task UpdateAsync(int id, UpdateTodoDto todoDto);
        Task DeleteAsync(int id);
    }
}