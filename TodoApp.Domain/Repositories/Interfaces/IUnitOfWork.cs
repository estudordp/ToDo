namespace TodoApp.Domain.Repositories
{
    /// <summary>
    /// Define a Unidade de Trabalho, responsável por agrupar operações transacionais
    /// e garantir que todas as mudanças sejam salvas (ou descartadas) como uma única unidade.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Exponha aqui os Repositórios específicos
        ITodoRepository TodoRepository { get; }

        // O método principal para persistir as mudanças no banco de dados
        Task CommitAsync();
    }
}