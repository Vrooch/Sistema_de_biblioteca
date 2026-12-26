using biblioteca.data;
using biblioteca.ui;
using biblioteca.view.interfaces;

namespace biblioteca.view
{
    internal class MenuViewer : IMenuViewer
    {
        //Lmebrar de atualizar o Switch case caso acressente novas opcoes.
        private readonly List<string> _opcoesDeMenu = new List<string>
        {
            "[1] Gerenciar Livros.",
            "[2] Gerenciar Leitores.",
            "[3] Gerenciar Empréstimos.",
            "[4] Dados.",
            "[5] Sair."
        };
        public int MostrarMenu()
        {   
            while (true)
            {
                try
                {
                    return ConsoleUI.ShowMenu(_opcoesDeMenu, "Menu inicial");
                }
                catch (ArgumentNullException ex)
                {
                    ConsoleUI.ShowErrorMessage(ex.Message);
                }
                catch(FormatException ex)
                {
                    ConsoleUI.ShowErrorMessage("Formato invalido. Favor insira um numero  inteiro.");
                }
                catch(OverflowException ex)
                {
                    ConsoleUI.ShowErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
                catch(Exception ex)
                {
                    ConsoleUI.ShowErrorMessage($"Erro inesperado: \n{ex.Message}");
                }               
            }
        }  
        public void ErrorMessage(string message)
        {
            ConsoleUI.ShowErrorMessage(message);
        }
    }
}