using biblioteca.data;

namespace biblioteca.view
{
    internal class menuViewer
    {
        public void MostrarMenu ()
        {
            Console.WriteLine("Menu Inicial");
            Console.WriteLine(new string(Settings.borderChar, Settings.messageSize));
            foreach (string option in OpcoesMenu())
            {
                Console.WriteLine(option);
            }
            Console.WriteLine("\n");
            Console.Write("Escolha uma opção: ");
            string input = Console.ReadLine();

            // Implementar switch case para lidar com as opcoes do menu
        }
        public List<string> OpcoesMenu()
        {
            return new List<string>
            {
                "1. Gerenciar Livros",
                "2. Gerenciar Leitores",
                "3. Gerenciar Empréstimos",
                "4. Dados",
                "5. Sair"
            };
        }
    }
}