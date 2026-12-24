using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace biblioteca.ui
{
    internal static class ConsoleUI
    {
        private static string _line = new string('-', 60);
        private static int _sleepTime = 2500;
        
        public static int ShowMenu(List<string> menuOptions, string? title, bool clear = true)
        {
            if(menuOptions is null) throw new ArgumentNullException("Menu nao deve ser null");
            if(title is null) throw new ArgumentNullException("title nao deve ser null");

            if (clear) Console.Clear();
            else Console.WriteLine("\n\n");

            Console.WriteLine(title);
            Console.WriteLine(_line);

            foreach(var option in menuOptions)
            {
                Console.WriteLine(option);
            }

            Console.Write("\n\nEscolha uma opção: ");
            return Convert.ToInt32(Console.ReadLine());
        }

        public static void ShowErrorMessage(string message, bool clear = true)
        {   
            if(message is null) message = "Erro nao identificado";

            if (clear) Console.Clear();
            else
            {
                Console.WriteLine();
                Console.WriteLine();
            }

            Console.WriteLine(_line);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erro: {message}");
            Console.ResetColor();
            Thread.Sleep(_sleepTime);
        }

        public static void AddLine(bool clear = true, int gap = 0)
        {
            if(clear) Console.Clear();

            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }
            
            Console.WriteLine(_line);
        }
        public static void AddGap(int gap = 1)
        {
            if (gap > 0)
            {
                for(int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }
        }

        public static int GetInt(string message, bool clear = true, int gap = 0)
        {
            if(message is null) throw new ArgumentNullException("A messagem nao deve ser nula");

            if(clear) Console.Clear();
            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }

            Console.Write(message + ": ");
            return Convert.ToInt32(Console.ReadLine());
        }

        public static string? Getstring(string message, bool clear = true, int gap = 0)
        {
            if(message is null) throw new ArgumentNullException("A messagem nao deve ser nula");

            if(clear) Console.Clear();
            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }

            Console.Write(message + ": ");
            return Console.ReadLine();
        }
        public static void MostrarTexto(string message, bool clear = true, int gap = 0)
        {
            if(message is null) throw new ArgumentNullException("A messagem nao deve ser nula");

            if(clear) Console.Clear();
            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }

            Console.WriteLine(message);
        }
        public static void EsperarUsuario()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Precione qualquer tecla para continuar ");
            Console.ReadKey();
        }
        public static void MensagemEspecial(string mensagem, bool clear = false, int gap = 2,  ConsoleColor cor = ConsoleColor.Green)
        {
            if(mensagem is null) throw new ArgumentNullException("A messagem nao deve ser nula");

            if(clear) Console.Clear();

            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }

            Console.WriteLine(_line);
            Console.ForegroundColor = cor;
            Console.WriteLine(mensagem);
            Console.ResetColor();

            Thread.Sleep(_sleepTime);
        }
        public static string? Pergunta(string pergunta, int gap = 2 )
        {
            if(gap> 0)
            {
                for (int i = 0; i < gap; i++)
                {
                    Console.WriteLine();
                }
            }

            Console.WriteLine(_line);
            Console.Write(pergunta);
            return Console.ReadLine();
        }
    }
}