using TodoApp.Application.Services.Interfaces;
using TodoApp.Domain.DTOs;
using TodoApp.Domain.Models;
using TodoApp.Domain.Repositories;

namespace TodoApp.Application.Services
{
    public class TodoService : ITodoService
    {
        private readonly IUnitOfWork _uow;

        // Injeta o Unit of Work
        public TodoService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Exemplo de Create: Lógica de Negócio + Persistência
        public async Task<TodoItemDto> CreateAsync(CreateTodoDto todoDto)
        {
            // Mapeamento DTO -> Model
            var todoItem = new TodoItem
            {
                Titulo = todoDto.Titulo,
                Descricao = todoDto.Descricao,
                DataVencimento = todoDto.DataVencimento,
                Status = TodoStatus.Pendente // Regra de negócio: Toda tarefa nova é Pendente
            };

            await _uow.TodoRepository.AddAsync(todoItem);
            await _uow.CommitAsync(); // Unit of Work commitando

            // Mapeamento Model -> DTO para Retorno
            return new TodoItemDto
            {
                Id = todoItem.Id,
                Titulo = todoItem.Titulo,
                Descricao = todoItem.Descricao,
                Status = todoItem.Status.ToString(),
                DataVencimento = todoItem.DataVencimento
            };
        }

        public async Task DeleteAsync(int id)
        {
            var existingItem = await _uow.TodoRepository.GetByIdAsync(id);

            if (existingItem == null)
            {
                throw new KeyNotFoundException($"Tarefa com ID {id} não encontrada.");
            }

            // 2. Marca para remoção e salva
            _uow.TodoRepository.Delete(existingItem);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<TodoItemDto>> GetAllAsync(TodoStatus? status, DateTime? dataVencimento)
        {
            // 1. Chama a Infraestrutura (Repository) para buscar os dados.
            var items = await _uow.TodoRepository.GetAllAsync(status, dataVencimento);

            // 2. Mapeamento Model (Domain) -> DTO (Domain)
            // A camada Service é responsável por essa conversão antes de devolver para a API.
            var dtos = items.Select(i => new TodoItemDto
            {
                Id = i.Id,
                Titulo = i.Titulo,
                Descricao = i.Descricao,
                Status = i.Status.ToString(), // Converte o Enum para String para o cliente
                DataVencimento = i.DataVencimento
            }).ToList();

            return dtos;
        }

        public async Task<TodoItemDto?> GetByIdAsync(int id)
        {
            var item = await _uow.TodoRepository.GetByIdAsync(id);

            if (item == null)
                return null;

            // Mapeamento Model -> DTO
            return new TodoItemDto
            {
                Id = item.Id,
                Titulo = item.Titulo,
                Descricao = item.Descricao,
                Status = item.Status.ToString(),
                DataVencimento = item.DataVencimento
            };
        }

        public async Task UpdateAsync(int id, UpdateTodoDto todoDto)
        {
            var existingItem = await _uow.TodoRepository.GetByIdAsync(id);

            if (existingItem == null)
            {
                // É responsabilidade da Application lançar exceções de domínio/recurso não encontrado.
                throw new KeyNotFoundException($"Tarefa com ID {id} não encontrada.");
            }

            // Mapeamento dos campos DTO -> Model
            existingItem.Titulo = todoDto.Titulo;
            existingItem.Descricao = todoDto.Descricao;
            existingItem.Status = todoDto.Status;
            existingItem.DataVencimento = todoDto.DataVencimento;

            // 2. Marca para atualização e salva
            _uow.TodoRepository.Update(existingItem);
            await _uow.CommitAsync();
        }
    }
}