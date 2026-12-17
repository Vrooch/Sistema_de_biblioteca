using biblioteca.data;
using biblioteca.ui;

namespace biblioteca.view
{
    internal class menuViewer
    {
        public void MostrarMenu ()
        {   

            int opcao = 0;
            while (true)
            {
                try{
                opcao = ConsoleUI.ShowMenu(OpcoesDeMenu(), "Menu inicial");

                break;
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

            Console.WriteLine(opcao);

            // Adicionar switch case + validacao de entrada (opcao)
            switch (opcao)
            {
                case(1):
                    Console.WriteLine("Gerenciar Livros ainda indisponivel");
                    break;
                case(2):
                    Console.WriteLine("Gerenciar Leitores ainda indisponivel");
                    break;
                case(3):
                    Console.WriteLine("Gerenciar Emprestimos ainda indisponivel");
                    break;
                case(4):
                    Console.WriteLine("Dados ainda indisponivel");
                    break;
                case(5):
                    return; //Finalizar applicacao
                default: 
                    ConsoleUI.ShowErrorMessage("Opcao inavlida, favor inserir um valor correspondente a uma opcao valida");
                    break;

            }
        }
        public List<string> OpcoesDeMenu()
        {
            //Caso mais uma opcao seja adicionada lembrar de atualizar os cases
            return new List<string>
            {
                "[1] Gerenciar Livros",
                "[2] Gerenciar Leitores",
                "[3] Gerenciar Empréstimos",
                "[4] Dados",
                "[5] Sair"
            };
        }
    }
}