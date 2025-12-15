using System.ComponentModel.DataAnnotations;

namespace TodoApp.Domain.DTOs
{
    /// <summary>
    /// Objeto de Transferência de Dados para criar uma nova tarefa (POST).
    /// </summary>
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [MaxLength(100, ErrorMessage = "O título não pode passar de 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de vencimento é obrigatória")]
        public DateTime DataVencimento { get; set; }
    }
}