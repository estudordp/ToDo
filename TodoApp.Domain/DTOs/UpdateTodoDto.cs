using System.ComponentModel.DataAnnotations;
using TodoApp.Domain.Models;

namespace TodoApp.Domain.DTOs
{
    /// <summary>
    /// Objeto de Transferência de Dados para atualizar uma tarefa existente (PUT).
    /// </summary>
    public class UpdateTodoDto
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O status é obrigatório")]
        public TodoStatus Status { get; set; } // Permite ao usuário alterar o status

        [Required(ErrorMessage = "A data de vencimento é obrigatória")]
        public DateTime DataVencimento { get; set; }
    }
}