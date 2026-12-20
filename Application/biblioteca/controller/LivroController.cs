using biblioteca.controller.interfaces;
using biblioteca.dto;
using biblioteca.view;
using biblioteca.view.interfaces;

namespace biblioteca.controller
{
    internal class LivroController : IController
    {
        private readonly ILivroViewer _livroViewer;

        internal LivroController()
        {
            _livroViewer = new LivroViewer();
        }
        public void IniciarMenu()
        {
            while (true)
            {
                switch (_livroViewer.MostrarMenu())
                {
                    case(1):
                        CadastrarLivro();
                        _livroViewer.ErrorMessage("Cadastro de livros ainda indiponivel.");
                        break;
                    case(2):
                        _livroViewer.ErrorMessage("Edicao de livros ainda indiponivrl.");
                        break;
                    case(3):
                        _livroViewer.ErrorMessage("Inativar livros ainda indiponivel.");
                        break;
                    case(4):
                        _livroViewer.ErrorMessage("Pesquisar livros ainda indiponivel.");
                        break;
                    case(5):
                        return;
                    default:
                        _livroViewer.ErrorMessage("Opcao inavlida, favor inserir um valor correspondente a uma opcao valida.");
                        break;
                }
            }
        }
        public void CadastrarLivro()
        {
            CriarLivroDTO novoLivro = _livroViewer.CadastrarLivro();

            Console.WriteLine(novoLivro.Titulo);
            Console.WriteLine(novoLivro.Autor);
            Console.WriteLine(novoLivro.Categoria);
            Console.WriteLine(novoLivro.Editora);

            Console.ReadKey();

            //dicionar parte do service ...
        }
    }
}