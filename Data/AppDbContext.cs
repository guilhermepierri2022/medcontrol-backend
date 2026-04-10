using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Models;

namespace MeuCrud.Api.Data;

// O AppDbContext é a classe principal do Entity Framework.
// Ele representa a conexão entre o sistema e o banco PostgreSQL.
public class AppDbContext : DbContext
{
    // O construtor recebe as configurações do banco
    // (connection string, provider, etc.)
    // Essas configurações vêm do Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Cada DbSet representa uma tabela no banco
    // O nome da propriedade será o nome da tabela
    public DbSet<Medico> Medicos { get; set; }

    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<Consulta> Consultas { get; set; }

    public DbSet<Prontuario> Prontuarios { get; set; }

    public DbSet<Receita> Receitas { get; set; }

    public DbSet<Remedio> Remedios { get; set; }
}