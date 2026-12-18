using biblioteca.data;
using biblioteca.ui;
using biblioteca.view.interfaces;

namespace biblioteca.view
{
    internal class MenuViewer : IMenuViewer
    {
        public int MostrarMenu()
        {   
            while (true)
            {
                try{
                return ConsoleUI.ShowMenu(OpcoesDeMenu(), "Menu inicial");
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
        private List<string> OpcoesDeMenu()
        {
            //Caso mais uma opcao seja adicionada lembrar de atualizar os cases
            return new List<string>
            {
                "[1] Gerenciar Livros.",
                "[2] Gerenciar Leitores.",
                "[3] Gerenciar Empréstimos.",
                "[4] Dados.",
                "[5] Sair."
            };
        }

        public void ErrorMessage(string message)
        {
            ConsoleUI.ShowErrorMessage(message);
        }
    }
}