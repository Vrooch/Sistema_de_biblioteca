using biblioteca.data;
using biblioteca.dto;
using biblioteca.exception;
using biblioteca.model;
using biblioteca.service.interfaces;
using bilbioteca.exception;

namespace biblioteca.service
{
    internal class LivroService : ILivroService
    {
        public void CadastrarLivro(CadastrarLivroDTO novoLivro)
        {
            // Validar DTO
            if(novoLivro is null) throw new ArgumentNullException("As informacoes necessarias nao foram fornecidas, o DTO esta nulo");

            Livro livro = new Livro(novoLivro.Titulo, novoLivro.Autor, novoLivro.Editora, novoLivro.Categoria);

            using (var db = new ApplicationContext())
            {
                db.Livro.Add(livro);
                db.SaveChanges();
            }
        }
        public void InativarLivro(int id)
        {
            if(id <= 0) throw new IdException("ID informado invalido, o numero do id deve corresponder a uma instancia no banco de dados.");

            using(var db = new ApplicationContext())
            {
                Livro livro = db.Livro.Find(id);
                livro.Inativar();
                
                db.SaveChanges();
            }
        }
        public void EditarLivro(){}
        public LivroDTO PegarDadosDoLivroPorId(int id)
        {
            if(id <= 0) throw new IdException("ID informado invalido, o numero do id deve corresponder a uma instancia no banco de dados.");
            
            LivroDTO dadosLivro = new LivroDTO();

            using(var db = new ApplicationContext())
            {
                Livro? livro = db.Livro.Find(id);

                if (livro is null) throw new LivroException("Livro nao identificado!!!");

                dadosLivro.LivroId = livro.LivroId;
                dadosLivro.Titulo = livro.Titulo;
                dadosLivro.Autor = livro.Autor;
                dadosLivro.Editora = livro.Editora;
                dadosLivro.Categoria = livro.Categoria;
                dadosLivro.DataCadastro = livro.DataCadastro;
                dadosLivro.Ativo = livro.Ativo;
            }

            return dadosLivro;
        }
        public void AlterarDadosLivro(LivroDTO dadosNovos, LivroDTO dadosOriginais) 
        {
            if(dadosNovos is null) throw new ArgumentNullException("Dados nulos, os novos dados do livro estao nulos!!");
            if(dadosOriginais is null) throw new ArgumentNullException("Dados nulos, os novos dados do livro estao nulos!!");

            using(var db = new ApplicationContext())
            {
                Livro livro = db.Livro.Find(dadosOriginais.LivroId);
                
                if(dadosNovos.Titulo is not null) livro.AlterarTitulo(dadosNovos.Titulo);
                if(dadosNovos.Autor is not null) livro.AlterarAutor(dadosNovos.Autor);
                if(dadosNovos.Editora is not null) livro.AlterarEditora(dadosNovos.Editora);
                if(dadosNovos.Categoria is not null) livro.AlterarCategoria(dadosNovos.Categoria);

                db.SaveChanges();
            }
            
        }
    }
}