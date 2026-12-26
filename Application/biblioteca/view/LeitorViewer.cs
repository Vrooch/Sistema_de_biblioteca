using biblioteca.dto;
using biblioteca.model;
using biblioteca.ui;

namespace biblioteca.view
{
    internal class LeitorViewer
    {
        private readonly List<string> _opcoesDeMenu = new List<string>
        {
            "[1] Cadastrar Leitor.",
            "[2] Editar perfil Leitor.",
            "[3] Inativar Leitor.",
            "[4] Pesquisar Leitor.",
            "[5] Sair."
        };
        public int MostrarMenu()
        {
            return ConsoleUI.ShowMenu(_opcoesDeMenu, "Modulo: Leitor");
        }
        public void ErrorMessage(string message)
        {
            ConsoleUI.ShowErrorMessage(message);
        }
        public LeitorDTO PegarDadosLeitor(string texto)
        {

            ConsoleUI.MostrarTexto(texto);
            ConsoleUI.AddLine(clear: false);

            return new LeitorDTO
            {
                Nome = ConsoleUI.GetString("Titulo do livro", clear: false),
                UltimoNome = ConsoleUI.GetString("Titulo do livro", clear: false),
                CPF = ConsoleUI.GetString("Titulo do livro", clear: false)
                
            };
        }
    }
}