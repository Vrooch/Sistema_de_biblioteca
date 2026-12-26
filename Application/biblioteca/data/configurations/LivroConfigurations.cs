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

           builder.Property(b => b.Titulo).HasColumnType($"VARCHAR({Livro.TamanhoPadraoTexto})").IsRequired();
           builder.Property(b => b.Autor).HasColumnType($"VARCHAR({Livro.TamanhoPadraoTexto})").IsRequired();
           builder.Property(b => b.Editora).HasColumnType($"VARCHAR({Livro.TamanhoPadraoTexto})").IsRequired();
           builder.Property(b => b.Categoria).HasColumnType($"VARCHAR({Livro.TamanhoPadraoTexto})").IsRequired();
           builder.Property(b => b.DataCadastro).HasColumnType("DATE").HasDefaultValueSql("GETDATE()").ValueGeneratedOnAdd().IsRequired();
           builder.Property(b => b.Ativo).HasDefaultValue(true).ValueGeneratedOnAdd().IsRequired();
        }
    }
}