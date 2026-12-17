using biblioteca.data;
using biblioteca.view;

string messagem = "Bem-vindo à Biblioteca! aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

Console.WriteLine(messagem.Length);

if (messagem.Length > Settings.messageSize)
{
    messagem = messagem.Substring(0, Settings.messageSize) + "\n" + messagem.Substring(Settings.messageSize);
}

string line = "";
for (int i = 0; i < messagem.Length; i++)
{
    line = new string(Settings.borderChar, Settings.messageSize);
}


Console.WriteLine(line);
Console.WriteLine(messagem);

Console.WriteLine("\n\n");

menuViewer menu = new menuViewer();
menu.MostrarMenu();
