using TodoApp.Domain.Repositories;
using TodoApp.Infra.Data; // Para usar o AppDbContext

namespace TodoApp.Infra.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private ITodoRepository? _todoRepository; // Usamos '?' para permitir Lazy Loading

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        // Implementação Lazy Loading do Repositório
        public ITodoRepository TodoRepository
        {
            get
            {
                // Se o repositório ainda não foi instanciado, crie-o.
                return _todoRepository ??= new TodoRepository(_context);
            }
        }

        // Salva todas as mudanças rastreadas pelo DbContext.
        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Implementação básica do IDisposable
        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}