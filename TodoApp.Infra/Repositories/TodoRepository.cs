using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Models;
using TodoApp.Domain.Repositories;
using TodoApp.Infra.Data;

namespace TodoApp.Infra.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _context;

        // Injeção de Dependência do Contexto
        public TodoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync(TodoStatus? status, DateTime? dataVencimento)
        {
            var query = _context.TodoItems.AsQueryable();

            // Filtragem por Status
            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            // Filtragem por Data de Vencimento (comparação por data, ignorando hora)
            if (dataVencimento.HasValue)
                query = query.Where(t => t.DataVencimento.Date == dataVencimento.Value.Date);

            return await query.ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            // O FindAsync busca o primeiro em memória (rastreamento do EF).
            return await _context.TodoItems.FindAsync(id);
        }

        public async Task AddAsync(TodoItem item)
        {
            // Adiciona a entidade ao contexto, marcando-a como 'Added'.
            // A persistência real ocorrerá no CommitAsync do UnitOfWork.
            await _context.TodoItems.AddAsync(item);
        }

        public void Update(TodoItem item)
        {
            // Marca a entidade como 'Modified'. O EF Core fará o update.
            _context.Entry(item).State = EntityState.Modified;
        }

        public void Delete(TodoItem item)
        {
            // Marca a entidade para remoção.
            _context.TodoItems.Remove(item);
        }
    }
}