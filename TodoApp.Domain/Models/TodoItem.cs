using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Domain.Models
{
    /// <summary>
    /// Entidade de Domínio que representa uma Tarefa (Todo) no sistema.
    /// </summary>
    public class TodoItem
    {
        [Key] // Define Id como chave primária
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [MaxLength(100)]
        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        [Required]
        // Armazena o enum de status
        public TodoStatus Status { get; set; } = TodoStatus.Pendente;

        [Required]
        public DateTime DataVencimento { get; set; }
    }
}