using biblioteca.controller.interfaces;
using biblioteca.view;
using biblioteca.view.interfaces;

namespace biblioteca.controller
{
    internal class MenuController
    {
        //Definido que o ciclo de vida das intancias dos controllers devem se limitar ao case

        private readonly IMenuViewer _menuViewer;

        internal MenuController()
        {
            _menuViewer = new MenuViewer();
        }   

        public void IniciarMenu()
        {
            while (true)
            {
                switch (_menuViewer.MostrarMenu())
                {
                    case(1):
                        IController livroController = new LivroController();
                        livroController.IniciarMenu();
                        break;
                    case(2):
                        _menuViewer.ErrorMessage("Gerenciar Leitores ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(3):
                        _menuViewer.ErrorMessage("Gerenciar Emprestimos ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(4):
                        _menuViewer.ErrorMessage("Dados ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(5):
                        return; //Finalizar applicacao
                    default:
                        _menuViewer.ErrorMessage("Opcao inavlida, favor inserir um valor correspondente a uma opcao valida");
                        break;

                }
            }
        }
    }
}