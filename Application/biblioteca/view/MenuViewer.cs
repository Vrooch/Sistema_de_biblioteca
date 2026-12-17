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
                    // definir um metodo UI para excecoes
                }
                // Adicionar os demais catch

            }


            // Implementar switch case para lidar com as opcoes do menu
        }
        public List<string> OpcoesDeMenu()
        {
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