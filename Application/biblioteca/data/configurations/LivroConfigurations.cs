using biblioteca.model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace biblioteca.data.configurations
{
    internal class LivroConfigurations : IEntityTypeConfiguration<Livro>
    {
        public void Configure(EntityTypeBuilder<Livro> builder)
        {
           builder.ToTable("Livros");
           builder.HasKey(b => b.LivroId);

           builder.Property(b => b.Titulo).HasColumnType("VARCHAR(40)").IsRequired();
           builder.Property(b => b.Autor).HasColumnType("VARCHAR(30)").IsRequired();
           builder.Property(b => b.Editora).HasColumnType("VARCHAR(30)").IsRequired();
           builder.Property(b => b.Categoria).HasColumnType("VARCHAR(30)").IsRequired();
           builder.Property(b => b).HasColumnType("DATE").HasDefaultValue("GETDATE()").ValueGeneratedOnAdd();
           builder.Property(b => b.Ativo).HasDefaultValue(true).ValueGeneratedOnAdd();
        }
    }
}