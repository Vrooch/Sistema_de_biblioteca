using System.Reflection;
using Azure.Identity;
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
            return ConsoleUI.ShowMenu(_opcoesDeMenu, "Modulo: Livros");
        }
        public void ErrorMessage(string message)
        {
            ConsoleUI.ShowErrorMessage(message);
        }
        public LivroDTO PegarDadosLivro(string texto)
        {

            ConsoleUI.MostrarTexto(texto);
            ConsoleUI.AddLine(clear: false);

            string? titulo = ConsoleUI.GetString("Titulo do livro", clear: false);
            string? autor = ConsoleUI.GetString("Autor do livro", clear: false);
            string? editora = ConsoleUI.GetString("Editora do livro", clear: false);
            string? categoria = ConsoleUI.GetString("Categoria do livro", clear: false);

            return new LivroDTO
            {
                Titulo = titulo,
                Autor = autor,
                Editora = editora,
                Categoria = categoria
            };
        }
        public int GetLivroId()
        {

            ConsoleUI.MostrarTexto("Identificar livro");
            ConsoleUI.AddLine(clear: false);

            return ConsoleUI.GetInt("Livro ID");

        }
        public void ShowDadosDoLivro(LivroDTO livro)
        {
            if(livro is null) throw new ArgumentNullException("Dados nulos, os dados do livro estao nulos!!");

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
        public void MensagemDeConfirmacao(string mensagem)
        {
            ConsoleUI.MensagemEspecial(mensagem);
        }   
        public bool PerguntaSimOuNao(string pergunta)
        {
            string? resposta = ConsoleUI.Pergunta(pergunta);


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
            return false;
        }
        public void MostrarDados(List<LivroDTO> livros)
        {
            int tentativas = 0;

            int totalItens = livros.Count;
            int paginaAtual = 1;
            int itensPorPagina = 5;
            int totalPaginas = (totalItens/itensPorPagina)+1;

            while (true)
            {
                if(tentativas > 2)
                {
                    ErrorMessage("Limite de tentativas atingido...");
                    return;
                }

                List<LivroDTO> livrosPagina = livros.Skip((paginaAtual-1)*itensPorPagina).Take(itensPorPagina).ToList();

                ConsoleUI.MostrarTexto($"Dados livros | Pagina {paginaAtual} / {totalPaginas} | total de itens {totalItens}");
                ConsoleUI.AddLine(clear: false);

                foreach(var item in livrosPagina)
                {
                    ConsoleUI.AddGap(1);
                    ConsoleUI.MostrarTexto(item.Titulo + " - " + item.Categoria, clear:false);
                    ConsoleUI.AddLine(clear:false);
                    ConsoleUI.MostrarTexto("ID: " + item.LivroId, clear:false);
                    ConsoleUI.MostrarTexto("Autor: " + item.Autor, clear:false);
                    ConsoleUI.MostrarTexto("Editora: " + item.Editora, clear:false);
                    ConsoleUI.MostrarTexto("Categoria: " + item.Categoria, clear:false);
                    ConsoleUI.MostrarTexto("Data Cadastro: " + item.DataCadastro, clear:false);
                    ConsoleUI.MostrarTexto("Ativo: " + item.Ativo, clear:false);
                }

                string? resposta = ConsoleUI.Pergunta("Acoes [S] Sair, [A] Anteiror, [P] Proximo :");
                
                if(resposta == "S" || resposta == "s")
                {
                    return;
                }
                else if(resposta == "A" || resposta == "a")
                {
                    if(paginaAtual == 1) continue;
                    paginaAtual--;
                    continue;
                }
                else if(resposta == "P" || resposta == "p")
                {
                    if(paginaAtual == totalPaginas) continue;
                    paginaAtual++;
                    continue;
                }
                else if(resposta is null)
                {
                    ConsoleUI.ShowErrorMessage("Resposta invaida", clear: false);
                }

                tentativas++;
            }
        }
    }
}

