using biblioteca.ui;
using biblioteca.view.interfaces;

namespace biblioteca.view
{
    internal class LivroViewer : ILivroViewer
    {
        public int MostrarMenu()
        {
            return 1;
        }
        public void ErrorMessage(string message)
        {
            ConsoleUI.ShowErrorMessage(message);
        }
        private List<string> OpcoesDeMenu()
        {
            //Lmebrar de atualizar o Switch case caso acressente novas opcoes.
            return new List<string>
            {
                "[1] Cadastrar Livro.",
                "[2] Editar Livro.",
                "[3] Remover Livro.",
                "[4] Sair."
            };
        }
    }
}