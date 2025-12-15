using TodoApp.Domain.Models;

namespace TodoApp.Domain.DTOs
{
    /// <summary>
    /// Objeto de Transferência de Dados para a resposta (GETs).
    /// Representa a estrutura de uma tarefa retornada ao cliente.
    /// </summary>
    public class TodoItemDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime DataVencimento { get; set; }
    }
}