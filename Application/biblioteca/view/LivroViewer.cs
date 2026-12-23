using System.Reflection;
using biblioteca.dto;
using biblioteca.ui;
using biblioteca.view.interfaces;

namespace biblioteca.view
{
    internal class LivroViewer : ILivroViewer
    {
        private readonly List<string> _opcoesDeMenu = new List<string>
        {
            "[1] Cadastrar Livro.",
            "[2] Editar Livro.",
            "[3] Inativar Livro.",
            "[4] Pesquisar Livro.",
            "[5] Sair."
        };
        public int MostrarMenu()
        {
            while (true)
            {
                try
                {
                    return ConsoleUI.ShowMenu(_opcoesDeMenu, "Modulo: Livros");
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
        public CadastrarLivroDTO CadastrarLivro()
        {
            while (true)
            {
                try
                {
                    ConsoleUI.MostrarTexto("Cadastrar Livro");
                    ConsoleUI.AddLine(clear: false);

                    string? titulo = ConsoleUI.Getstring("Titulo do livro", clear: false);
                    string? autor = ConsoleUI.Getstring("Autor do livro", clear: false);
                    string? editora = ConsoleUI.Getstring("Editora do livro", clear: false);
                    string? categoria = ConsoleUI.Getstring("Categoria do livro", clear: false);

                    return new CadastrarLivroDTO
                    {
                        Titulo = titulo,
                        Autor = autor,
                        Editora = editora,
                        Categoria = categoria
                    };
                }
                catch(ArgumentNullException ex)
                {
                    ConsoleUI.ShowErrorMessage(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleUI.ShowErrorMessage($"Erro Inesperado: \n{ex.Message}");
                }
            }
        }
        public int GetLivroId()
        {
            while (true)
            {
                try
                {
                    
                    ConsoleUI.MostrarTexto("Identificar livro");
                    ConsoleUI.AddLine(clear: false);

                    return ConsoleUI.GetInt("Livro ID");
                }
                catch(ArgumentNullException ex)
                {
                    ConsoleUI.ShowErrorMessage(ex.Message);
                }
                catch(FormatException)
                {
                    ConsoleUI.ShowErrorMessage("O Id deve ser um numero inteiro valido");
                }
                catch (OverflowException)
                {
                    ConsoleUI.ShowErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
            }
        }
        public void ShowDadosDoLivro(LivroDTO livro)
        {
            if(livro is null) throw new ArgumentNullException("Dados nulos, os dados do livro estao nulos!!");

            try
            {
                ConsoleUI.MostrarTexto("Dados do livro");
                ConsoleUI.AddLine(clear: false);
                ConsoleUI.MostrarTexto($"Livro ID: {livro.LivroId?.ToString() ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Titulo: {livro.Titulo ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Autor: {livro.Autor ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Editora: {livro.Editora ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Categoria: {livro.Categoria ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Cadastrado em: {livro.DataCadastro?.ToShortDateString() ?? "..."}", clear: false);
                ConsoleUI.MostrarTexto($"Ativo: {livro.Ativo?.ToString()??"..."}", clear: false);
            }
            catch(ArgumentNullException ex)
            {
                ConsoleUI.ShowErrorMessage(ex.Message);
            }
            catch(Exception ex)
            {
                ConsoleUI.ShowErrorMessage($"Erro inesperado: {ex.Message}");
            }
        }
        public LivroDTO EditarLivro()
        {
            while (true)
            {
                try
                {
                    ConsoleUI.MostrarTexto("Editar Livro");
                    ConsoleUI.AddLine(clear: false);

                    string? titulo = ConsoleUI.Getstring("Titulo do livro", clear: false);
                    string? autor = ConsoleUI.Getstring("Autor do livro", clear: false);
                    string? editora = ConsoleUI.Getstring("Editora do livro", clear: false);
                    string? categoria = ConsoleUI.Getstring("Categoria do livro", clear: false);

                    return new LivroDTO
                    {
                        Titulo = titulo,
                        Autor = autor,
                        Editora = editora,
                        Categoria = categoria
                    };
                }
                catch(ArgumentNullException ex)
                {
                    ConsoleUI.ShowErrorMessage(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleUI.ShowErrorMessage($"Erro Inesperado: \n{ex.Message}");
                }
            }
        }
        public void MensagemDeConfirmacao(string mensagem)
        {
            ConsoleUI.MensagemEspecial(mensagem);
        }   

        public bool PerguntaSimOuNao(string pergunta)
        {

            int tentativas = 0;
            while (true)
            {
                if(tentativas > 3) return false;

                string? resposta = ConsoleUI.PerguntaSimOuNao(pergunta);


                if(resposta is null)
                {
                    ConsoleUI.ShowErrorMessage("Resposta invaida", clear: false);
                }
                if(resposta == "S" || resposta == "s")
                {
                    return true;
                }
                if(resposta == "N" || resposta == "n")
                {
                    return false;
                }
                
                ConsoleUI.ShowErrorMessage("Resposta invaida", clear: false);
                tentativas++;
            }
        }
    }


}