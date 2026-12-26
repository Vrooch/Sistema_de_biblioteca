using biblioteca.dto;

namespace biblioteca.view.interfaces
{
    internal interface ILivroViewer
    {
        public int MostrarMenu();
        public void ErrorMessage(string message);
        public LivroDTO PegarDadosLivro(string text);
        public int GetLivroId();
        public void ShowDadosDoLivro(LivroDTO livro);
        public void MensagemDeConfirmacao(string mensagem);
        public bool PerguntaSimOuNao(string pergunta);
        public void MostrarDados(List<LivroDTO> livros);

    }
}