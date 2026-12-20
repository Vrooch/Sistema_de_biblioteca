using System.Reflection;
using biblioteca.model;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.data
{
    internal class ApplicationContext : DbContext
    {
        DbSet<Livro> Livro {get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(); //Adicionar a string de conexao
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
        }
    }
}