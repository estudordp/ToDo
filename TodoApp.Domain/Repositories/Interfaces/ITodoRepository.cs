using TodoApp.Domain.Models;

namespace TodoApp.Domain.Repositories
{
    public interface ITodoRepository
    {
        // Consulta com filtros (atende ao requisito de filtragem)
        Task<IEnumerable<TodoItem>> GetAllAsync(TodoStatus? status, DateTime? dataVencimento);

        // Consulta por ID
        Task<TodoItem?> GetByIdAsync(int id);

        // Adiciona um item ao contexto de rastreamento (não salva no banco ainda)
        Task AddAsync(TodoItem item);

        // Marca um item existente para atualização (não salva no banco ainda)
        void Update(TodoItem item);

        // Marca um item para remoção (não salva no banco ainda)
        void Delete(TodoItem item);
    }
}