using System.Runtime.InteropServices;

namespace biblioteca.ui
{
    internal static class ConsoleUI
    {
        internal static string line = new string('-', 60);
        
        public static int ShowMenu(List<string>? menuOptions, string? title, bool clear = true)
        {
            if(menuOptions is null) throw new ArgumentNullException("Menu nao deve ser null");
            if(title is null) throw new ArgumentNullException("title nao deve ser null");

            Console.Clear();
            Console.WriteLine(title);
            Console.WriteLine(ConsoleUI.line);

            foreach(var option in menuOptions)
            {
                Console.WriteLine(option);
            }

            Console.Write("\n\nEscolha uma opção: ");
            return Convert.ToInt32(Console.ReadLine());
        }
    }
}