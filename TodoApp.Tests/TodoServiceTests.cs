using Moq;
using TodoApp.Application.Services;
using TodoApp.Domain.DTOs;
using TodoApp.Domain.Models;
using TodoApp.Domain.Repositories;

namespace TodoApp.Tests
{
    public class TodoServiceTests
    {
        // Objetos simulados
        private readonly Mock<IUnitOfWork> _mockUow;
        private readonly Mock<ITodoRepository> _mockRepo;
        private readonly TodoService _todoService;

        public TodoServiceTests()
        {
            // Inicialização dos Mocks
            _mockRepo = new Mock<ITodoRepository>();
            _mockUow = new Mock<IUnitOfWork>();

            // Configura o UoW para retornar o nosso mock de Repositório
            _mockUow.Setup(uow => uow.TodoRepository).Returns(_mockRepo.Object);

            // Cria o serviço, injetando o objeto simulado do Unit of Work
            _todoService = new TodoService(_mockUow.Object);
        }

        [Fact]
        public async Task ObterTodosAssincrono_DeveRetornarItensFiltrados_QuandoStatusForFornecido()
        {
            // Arrange
            var expectedStatus = TodoStatus.Concluido;
            var mockList = new List<TodoItem>
            {
                new TodoItem { Id = 1, Status = expectedStatus, Titulo = "Tarefa Concluída 1" },
                new TodoItem { Id = 2, Status = expectedStatus, Titulo = "Tarefa Concluída 2" }
            };

            // Configura o mock do Repositório: quando chamar GetAllAsync com o status 'Concluido', retorna a lista mockada.
            _mockRepo.Setup(repo => repo.GetAllAsync(expectedStatus, null))
                     .ReturnsAsync(mockList);

            // Act
            var result = await _todoService.GetAllAsync(expectedStatus, null);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, item => Assert.Equal(expectedStatus.ToString(), item.Status));

            // Verifica se o método correto na Infraestrutura foi chamado UMA VEZ
            _mockRepo.Verify(repo => repo.GetAllAsync(expectedStatus, null), Times.Once);
        }

        [Fact]
        public async Task CriarAssincrono_DeveDefinirStatusComoPendente_EComitar()
        {
            // Arrange
            var createDto = new CreateTodoDto
            {
                Titulo = "Nova Tarefa",
                Descricao = "Teste",
                DataVencimento = DateTime.Today
            };

            // Act
            var resultDto = await _todoService.CreateAsync(createDto);

            // Assert
            // 1. Verifica se a regra de negócio foi aplicada (Status Pendente)
            Assert.Equal(TodoStatus.Pendente.ToString(), resultDto.Status);

            // 2. Verifica se o método AddAsync foi chamado na Infraestrutura
            _mockRepo.Verify(repo => repo.AddAsync(It.IsAny<TodoItem>()), Times.Once);

            // 3. Verifica se a transação foi salva (Unit of Work)
            _mockUow.Verify(uow => uow.CommitAsync(), Times.Once);
        }

        [Fact]
        public async Task ExcluirAssincrono_DeveLancarChaveNaoEncontradaExcecao_QuandoItemNaoExiste()
        {
            // Arrange
            var nonExistentId = 99;
            // Configura o mock para retornar null (item não encontrado)
            _mockRepo.Setup(repo => repo.GetByIdAsync(nonExistentId)).ReturnsAsync((TodoItem?)null);

            // Act & Assert
            // Espera que o serviço lance a exceção KeyNotFoundException
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _todoService.DeleteAsync(nonExistentId));

            // Verifica se o Commit NUNCA foi chamado (transação não deve ocorrer)
            _mockUow.Verify(uow => uow.CommitAsync(), Times.Never);
        }
    }
}