using System.Reflection;
using biblioteca.model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace biblioteca.data
{
    internal class ApplicationContext : DbContext
    {
        public DbSet<Livro> Livro {get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();

            
            string connectionString = configuration["ConnectionString"]!;
            optionsBuilder.UseSqlServer(connectionString); //Adicionar a string de conexao
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
        }
    }
}

