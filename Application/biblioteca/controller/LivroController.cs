using biblioteca.controller.interfaces;
using biblioteca.dto;
using biblioteca.exception;
using biblioteca.service;
using biblioteca.service.interfaces;
using biblioteca.view;
using biblioteca.view.interfaces;
using bilbioteca.exception;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.controller
{
    internal class LivroController : IController
    {
        private readonly ILivroViewer _livroViewer;
        private readonly ILivroService _livroService;

        internal LivroController()
        {
            _livroViewer = new LivroViewer();
            _livroService = new LivroService();
        }
        public void IniciarMenu()
        {
            while (true)
            {
                try
                {
                    switch (_livroViewer.MostrarMenu())
                    {
                        case(1):
                            CadastrarLivro();
                            break;
                        case(2):
                            AlterarLivro();
                            break;
                        case(3):
                            InativarLivro();
                            break;
                        case(4):
                            PesquisarLivro();
                            break;
                        case(5):
                            return;
                        default:
                            _livroViewer.ErrorMessage("Opcao inavlida, favor inserir um valor correspondente a uma opcao valida.");
                            break;
                    }   
                }
                catch (ArgumentNullException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(FormatException ex)
                {
                    _livroViewer.ErrorMessage("Formato invalido. Favor insira um numero  inteiro.");
                }
                catch(OverflowException ex)
                {
                    _livroViewer.ErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
                catch(Exception ex)
                {
                    _livroViewer.ErrorMessage($"Erro inesperado: \n{ex.Message}");
                }    
            }
        }
        public void CadastrarLivro()
        {
            int tentativas = 0;
            while (true)
            {
                try
                {
                    if(tentativas > 2)
                    {
                        _livroViewer.ErrorMessage("Maximo de tentativas atingido...");
                        return;
                    }

                    _livroService.CadastrarLivro(_livroViewer.PegarDadosLivro("Cadastrar Livro"));
                    
                    _livroViewer.MensagemDeConfirmacao("Livro cadastrado com suceso!!!");

                    return;
                }
                catch(ArgumentNullException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(TooLargeException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(DbUpdateException ex)
                {
                    _livroViewer.ErrorMessage($"Falha ao persistir os dados no banco.\n{ex.Message}");
                }
                catch(SqlException ex)
                {
                    _livroViewer.ErrorMessage($"Erros originados no SQL Server, como problemas de conexão, violação de restrições ou timeout.\n{ex.Message}");
                }
                catch(InvalidOperationException ex)
                {
                    _livroViewer.ErrorMessage($"Operação inválida no contexto do EF Core ou na configuração do modelo.\n{ex.Message}");
                }
                catch (Exception ex)
                {
                    _livroViewer.ErrorMessage($"Erro Inesperado: \n{ex.Message}");
                }

                tentativas++;
            }
        }
        public void InativarLivro()
        {
            int tentativas = 0;

            while (true)
            {
                if(tentativas > 2)
                {
                    _livroViewer.ErrorMessage("Maximo de tentativas atingido...");
                    return;
                }
                try
                {
                    // Pegar o id do livro que ira ser modificado
                    LivroDTO DadosLivro = _livroService.PegarDadosDoLivroPorId(_livroViewer.GetLivroId());

                    // Mostrar via viewer;
                    _livroViewer.ShowDadosDoLivro(DadosLivro);

                    // Pegar confirmacao com o usuario
                    if(_livroViewer.PerguntaSimOuNao("Seguir com a inativacao ([S] sim | [N] Nao): "))
                    {
                        // Inativar Livro
                        _livroService.InativarLivro(DadosLivro.LivroId??0);

                        // Mensagem de confirmacao.
                        _livroViewer.MensagemDeConfirmacao("Livro inativado com suceso!!!");
                    }
                    return;
                }
                catch(IdException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(ArgumentNullException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(FormatException)
                {
                    _livroViewer.ErrorMessage("O Id deve ser um numero inteiro valido");
                }
                catch (OverflowException)
                {
                    _livroViewer.ErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
                catch(TooLargeException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(DbUpdateException ex)
                {
                    _livroViewer.ErrorMessage($"Falha ao persistir os dados no banco.\n{ex.Message}");
                }
                catch(SqlException ex)
                {
                    _livroViewer.ErrorMessage($"Erros originados no SQL Server, como problemas de conexão, violação de restrições ou timeout.\n{ex.Message}");
                }
                catch(InvalidOperationException ex)
                {
                    _livroViewer.ErrorMessage($"Operação inválida no contexto do EF Core ou na configuração do modelo.\n{ex.Message}");
                }
                catch (Exception ex)
                {
                    _livroViewer.ErrorMessage($"Erro inesperado.\n{ex.Message}");
                }

                tentativas++;
            }
        }
        public void AlterarLivro()
        {
            int tentativas = 0;

            while (true)
            {
                if(tentativas > 2)
                {
                    _livroViewer.ErrorMessage("Maximo de tentativas atingido...");
                    return;
                }

                try
                {
                    // Pegar o id do livro que ira ser midificado
                    LivroDTO dadosOriginalLivro = _livroService.PegarDadosDoLivroPorId(_livroViewer.GetLivroId());

                    // Mostrar via viewer;
                    _livroViewer.ShowDadosDoLivro(dadosOriginalLivro);

                    // Pegar confirmacao com o usuario
                    if(_livroViewer.PerguntaSimOuNao("Seguir com a alteracao ([S] sim | [N] Nao): "))
                    {
                        // Pegar novos dados;
                        LivroDTO dadosNovosLivro = _livroViewer.PegarDadosLivro("Editar Livro");
                        
                        // Alterar dados;
                        _livroService.AlterarDadosLivro(dadosNovosLivro, dadosOriginalLivro);

                        // Mensagem de confirmacao.
                        _livroViewer.MensagemDeConfirmacao("Livro alterado com suceso!!!");
                    }
                    return;
                }
                catch(IdException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(ArgumentNullException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(FormatException)
                {
                    _livroViewer.ErrorMessage("O Id deve ser um numero inteiro valido");
                }
                catch (OverflowException)
                {
                    _livroViewer.ErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
                catch(TooLargeException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(DbUpdateException ex)
                {
                    _livroViewer.ErrorMessage($"Falha ao persistir os dados no banco.\n{ex.Message}");
                }
                catch(SqlException ex)
                {
                    _livroViewer.ErrorMessage($"Erros originados no SQL Server, como problemas de conexão, violação de restrições ou timeout.\n{ex.Message}");
                }
                catch(InvalidOperationException ex)
                {
                    _livroViewer.ErrorMessage($"Operação inválida no contexto do EF Core ou na configuração do modelo.\n{ex.Message}");
                }
                catch (Exception ex)
                {
                    _livroViewer.ErrorMessage($"Erro inesperado.\n{ex.Message}");
                }

                tentativas++;
            }
        }
        public void PesquisarLivro()
        {
            int tentativas = 0;

            while (true)
            {
                if(tentativas > 2)
                {
                    _livroViewer.ErrorMessage("Maximo de tentativas atingido...");
                    return;
                }

                try
                {
                    // Pegar os dados do livro
                    LivroDTO dadosPesquisa = _livroViewer.PegarDadosLivro("Pesquisar livros");

                    // Filtrar banco de dados combase nos campos nao nulos.
                    List<LivroDTO> resultadoPesquisa = _livroService.FiltrarLivros(dadosPesquisa);

                    // Mostrar na tela paginado 10 em 10 (tecla S para sair)
                    _livroViewer.MostrarDados(resultadoPesquisa);

                    return;

                }
                catch(IdException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(ArgumentNullException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(FormatException)
                {
                    _livroViewer.ErrorMessage("O Id deve ser um numero inteiro valido");
                }
                catch (OverflowException)
                {
                    _livroViewer.ErrorMessage("Numero muito grande. Favor insira um numero inteiro valido.");
                }
                catch(TooLargeException ex)
                {
                    _livroViewer.ErrorMessage(ex.Message);
                }
                catch(DbUpdateException ex)
                {
                    _livroViewer.ErrorMessage($"Falha ao persistir os dados no banco.\n{ex.Message}");
                }
                catch(SqlException ex)
                {
                    _livroViewer.ErrorMessage($"Erros originados no SQL Server, como problemas de conexão, violação de restrições ou timeout.\n{ex.Message}");
                }
                catch(InvalidOperationException ex)
                {
                    _livroViewer.ErrorMessage($"Operação inválida no contexto do EF Core ou na configuração do modelo.\n{ex.Message}");
                }
                catch (Exception ex)
                {
                    _livroViewer.ErrorMessage($"Erro inesperado.\n{ex.Message}");
                }

                tentativas++;
            }
        }
    }
}