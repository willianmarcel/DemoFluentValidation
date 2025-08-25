using DemoFluent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DemoFluent.Infrastructure.Data.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Account> Accounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas as configurações de entidades que estiverem neste assembly
        // (bom para organizar configurações em arquivos separados)
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Exemplo de configuração diretamente aqui:
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AccountHolderName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Document).IsRequired().HasMaxLength(14);
            entity.Property(e => e.Balance);
        });

        base.OnModelCreating(modelBuilder);
    }
}
