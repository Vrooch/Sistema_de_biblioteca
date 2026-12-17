using System.Runtime.InteropServices;

namespace biblioteca.ui
{
    internal static class ConsoleUI
    {
        private static string _line = new string('-', 60);
        private static int _sleepTime = 2500;
        
        public static int ShowMenu(List<string>? menuOptions, string? title, bool clear = true)
        {
            if(menuOptions is null) throw new ArgumentNullException("Menu nao deve ser null");
            if(title is null) throw new ArgumentNullException("title nao deve ser null");

            if (clear) Console.Clear();
            else Console.WriteLine("\n\n");

            Console.WriteLine(title);
            Console.WriteLine(ConsoleUI._line);

            foreach(var option in menuOptions)
            {
                Console.WriteLine(option);
            }

            Console.Write("\n\nEscolha uma opção: ");
            return Convert.ToInt32(Console.ReadLine());
        }

        public static void ShowErrorMessage(string message, bool clear = true)
        {   
            if (clear) Console.Clear();
            else Console.WriteLine("\n\n");

            Console.WriteLine(ConsoleUI._line);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erro: {message}");
            Console.ResetColor();
            Thread.Sleep(ConsoleUI._sleepTime);

            Console.WriteLine("a");
        }
    }
}