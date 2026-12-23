using biblioteca.dto;

namespace biblioteca.view.interfaces
{
    internal interface ILivroViewer
    {
        public int MostrarMenu();
        public void ErrorMessage(string message);
        public CadastrarLivroDTO CadastrarLivro();
        public int GetLivroId();
        public void ShowDadosDoLivro(LivroDTO livro);
        public LivroDTO EditarLivro();
        public void MensagemDeConfirmacao(string mensagem);
        public bool PerguntaSimOuNao(string pergunta);
    }
}