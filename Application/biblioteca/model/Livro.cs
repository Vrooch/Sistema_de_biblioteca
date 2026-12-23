using biblioteca.exception;

namespace biblioteca.model
{
    internal class Livro
    {
        // Definir o tamanho padrao de strings tanto nos metodos de validacoes quanto na configuracao do FluentAPI
        public static int TamanhoPadraoTexto = 40; 
        internal int LivroId {get; private set;}
        internal string Titulo {get; private set;}
        internal string Autor {get; private set;}
        internal string Editora {get; private set;}
        internal string Categoria {get; private set;}
        internal DateTime DataCadastro {get; private set;}
        internal bool Ativo {get; private set;} = true; // Garante que novas instancias vao comecar com true ao inves do valor padrao false, ao mesmo tempo que nao atrapalha a recuperacao do banco de dados

        protected Livro(){}
        internal Livro(string? titulo, string? autor, string? editora, string? categoria)
        {
            // Validado parametros nulos
            if(titulo is null) throw new ArgumentNullException("O titulo nao informado, o titulo deve ser preenchido com um nome valido");
            if(autor is null) throw new ArgumentNullException("O Autor nao informado, o autor  deve ser preenchido com um nome valido");
            if(editora is null) throw new ArgumentNullException("A editora nao informado, a editora  deve ser preenchido com um nome valido");
            if(categoria is null) throw new ArgumentNullException("A categoria nao informado, a categoria  deve ser preenchido com um nome valido");

            // Validando o tamanho dos campos
            if(ValidarTamanhoTitulo(titulo)) throw new TooLargeException("Titulo muito grande, O titulo e limitado a 40 caracteres");
            if(ValidarTamanhoAutor(autor)) throw new TooLargeException("Nome do autor muito grande, O nome do autor e limitado a 40 caracteres");
            if(ValidarTamanhoEditora(editora)) throw new TooLargeException("Nome da editora muito grande, O nome da editora e limitado a 40 caracteres");
            if(ValidarTamanhoCategoria(categoria)) throw new TooLargeException("Categoria muito grande, A categoria e limitado a 40 caracteres");

            // Atribuindo valores as propiedades;
            Titulo = titulo;
            Autor = autor;
            Editora = editora;
            Categoria = categoria;
        }
        private bool ValidarTamanhoTitulo(string titulo)
        {
            return (titulo.Length>TamanhoPadraoTexto);
        }
        private bool ValidarTamanhoAutor(string autor)
        {
            return (autor.Length>TamanhoPadraoTexto);
        }
        private bool ValidarTamanhoEditora(string Editora)
        {
            return (Editora.Length>TamanhoPadraoTexto);
        }
        private bool ValidarTamanhoCategoria(string categoria)
        {
            return (categoria.Length>TamanhoPadraoTexto);
        }
        internal void Inativar()
        {
            Ativo = false;
        }
        public void AlterarTitulo(string titulo)
        {
            if(ValidarTamanhoTitulo(titulo)) throw new TooLargeException("Titulo muito grande, O titulo e limitado a 40 caracteres");
            Titulo = titulo;
        }
        public void AlterarAutor(string autor)
        {
            if(ValidarTamanhoAutor(autor)) throw new TooLargeException("Nome do autor muito grande, O nome do autor e limitado a 40 caracteres");
            Autor = autor;
        }
        public void AlterarEditora(string editora)
        {
            if(ValidarTamanhoEditora(editora)) throw new TooLargeException("Nome da editora muito grande, O nome da editora e limitado a 40 caracteres");
            Editora = Editora;
        }
        public void AlterarCategoria(string categoria)
        {
            if(ValidarTamanhoCategoria(categoria)) throw new TooLargeException("Categoria muito grande, A categoria e limitado a 40 caracteres");
            Categoria = categoria;
        }
    }
}
