using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Models;

namespace TodoApp.Infra.Data
{
    public class AppDbContext : DbContext
    {
        // O DbSet representa a coleção de entidades no banco de dados.
        // O nome da propriedade (TodoItems) será o nome da sua tabela no SQLite.
        public DbSet<TodoItem> TodoItems { get; set; } = default!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração de Enum para o SQLite (Armazenado como String)
            modelBuilder.Entity<TodoItem>()
                .Property(t => t.Status)
                .HasConversion<string>();
        }
    }
}