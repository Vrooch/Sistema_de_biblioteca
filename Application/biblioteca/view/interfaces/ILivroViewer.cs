using biblioteca.dto;

namespace biblioteca.view.interfaces
{
    internal interface ILivroViewer
    {
        public int MostrarMenu();
        public void ErrorMessage(string message);
        public CriarLivroDTO CadastrarLivro();
        public int GetLivroId();
        public void ShowLivro(LivroDTO livro);
        public LivroDTO AtulizarLivro();
    }
}