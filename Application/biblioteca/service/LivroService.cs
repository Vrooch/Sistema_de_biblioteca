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
        public void CadastrarLivro(LivroDTO novoLivro)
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
            if(dadosOriginais is null) throw new ArgumentNullException("Dados nulos, os dados originais do livro estao nulos!!");

            using(var db = new ApplicationContext())
            {
                Livro livro = db.Livro.Find(dadosOriginais.LivroId);
                
                if(!string.IsNullOrWhiteSpace(dadosNovos.Titulo)) livro.AlterarTitulo(dadosNovos.Titulo);
                if(!string.IsNullOrWhiteSpace(dadosNovos.Autor)) livro.AlterarAutor(dadosNovos.Autor);
                if(!string.IsNullOrWhiteSpace(dadosNovos.Editora)) livro.AlterarEditora(dadosNovos.Editora);
                if(!string.IsNullOrWhiteSpace(dadosNovos.Categoria)) livro.AlterarCategoria(dadosNovos.Categoria);

                db.SaveChanges();
            }
            
        }

        public List<LivroDTO> FiltrarLivros(LivroDTO dadosPesquisa)
        {
            if(dadosPesquisa is null) throw new ArgumentNullException("Dados nulos, os dados de pesquisa estao nulos");

            List<Livro> livros = null;

            using(var db = new ApplicationContext())
            {
                livros = db.Livro.ToList();
            }

            if(livros is null) throw new ArgumentNullException("Livros nao encontrados");

            if(!string.IsNullOrWhiteSpace(dadosPesquisa.Titulo)) livros = livros.Where(l => l.Titulo == dadosPesquisa.Titulo).ToList();
            if(!string.IsNullOrWhiteSpace(dadosPesquisa.Autor)) livros = livros.Where(l => l.Autor == dadosPesquisa.Autor).ToList();
            if(!string.IsNullOrWhiteSpace(dadosPesquisa.Editora)) livros = livros.Where(l => l.Editora == dadosPesquisa.Editora).ToList();
            if(!string.IsNullOrWhiteSpace(dadosPesquisa.Categoria)) livros = livros.Where(l => l.Categoria == dadosPesquisa.Categoria).ToList();

            List<LivroDTO> resultado =  livros.Select(livro => new LivroDTO
            {
                LivroId = livro.LivroId,
                Titulo = livro.Titulo,
                Autor = livro.Autor,
                Editora = livro.Editora,
                Categoria = livro.Categoria,
                DataCadastro = livro.DataCadastro,
                Ativo = livro.Ativo
            }).ToList();

            if(resultado.Count == 0) throw new ArgumentNullException("Lista vazia, Nao foram encontrados dados");

            return resultado;
        }
    }
}

