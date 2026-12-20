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
        public CriarLivroDTO CadastrarLivro()
        {
            string? titulo = null;
            string? autor = null;
            string? editora = null;
            string? categoria = null;

            while (true)
            {
                try
                {
                    ConsoleUI.MostrarTexto("CadastrarLivro");
                    ConsoleUI.AddLine(clear: false);

                    titulo = ConsoleUI.Getstring("Titulo do livro", clear: false);
                    autor = ConsoleUI.Getstring("Autor do livro", clear: false);
                    editora = ConsoleUI.Getstring("Editora do livro", clear: false);
                    categoria = ConsoleUI.Getstring("Categoria do livro", clear: false);

                    break;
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

            return new CriarLivroDTO
            {
                Titulo = titulo,
                Autor = autor,
                Editora = editora,
                Categoria = categoria
            };

        }
        public int GetLivroId()
        {
            while (true)
            {
                try
                {
                    
                    ConsoleUI.MostrarTexto("Pegar ID");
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
        public void ShowLivro(LivroDTO livro)
        {
            try
            {
                ConsoleUI.MostrarTexto("Dados do livro");
                ConsoleUI.AddLine(clear: false);
                ConsoleUI.MostrarTexto($"Livro ID: {livro.LivroId?.ToString() ?? "..."}");
                ConsoleUI.MostrarTexto($"Titulo: {livro.Titulo ?? "..."}");
                ConsoleUI.MostrarTexto($"Autor: {livro.Autor ?? "..."}");
                ConsoleUI.MostrarTexto($"Editora: {livro.Editora ?? "..."}");
                ConsoleUI.MostrarTexto($"Categoria: {livro.Categoria ?? "..."}");
                ConsoleUI.MostrarTexto($"Cadastrado em: {livro.DataCadastro?.ToShortDateString() ?? "..."}");
                ConsoleUI.MostrarTexto($"Ativo: {livro.Ativo?.ToString()??"..."}");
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
        public LivroDTO AtulizarLivro()
        {
            string? titulo = null;
            string? autor = null;
            string? editora = null;
            string? categoria = null;

            while (true)
            {
                try
                {
                    ConsoleUI.MostrarTexto("Atualizar dados", clear: false, gap: 2);
                    ConsoleUI.AddLine(clear: false);

                    titulo = ConsoleUI.Getstring("Titulo do livro", clear: false);
                    autor = ConsoleUI.Getstring("Autor do livro", clear: false);
                    editora = ConsoleUI.Getstring("Editora do livro", clear: false);
                    categoria = ConsoleUI.Getstring("Categoria do livro", clear: false);

                    break;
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

            return new LivroDTO
            {
                Titulo = titulo,
                Autor = autor,
                Editora = editora,
                Categoria = categoria
            };
        }
    }


}