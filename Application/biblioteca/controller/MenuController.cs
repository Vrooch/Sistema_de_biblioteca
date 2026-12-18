using biblioteca.view;
using biblioteca.view.interfaces;

namespace biblioteca.controller
{
    internal class MenuController
    {
        //Definido que o ciclo de vida das intancias dos controllers devem se limitar ao case

        internal readonly IMenuViewer menuViewer;

        internal MenuController()
        {
            menuViewer = new MenuViewer();
        }   

        public void IniciarMenu()
        {
            while (true)
            {
                switch (menuViewer.MostrarMenu())
                {
                    case(1):
                        menuViewer.ErrorMessage("Gerenciar Livros ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(2):
                        menuViewer.ErrorMessage("Gerenciar Leitores ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(3):
                        menuViewer.ErrorMessage("Gerenciar Emprestimos ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(4):
                        menuViewer.ErrorMessage("Dados ainda indisponivel");
                        Thread.Sleep(1500);
                        break;
                    case(5):
                        return; //Finalizar applicacao
                    default:
                        menuViewer.ErrorMessage("Opcao inavlida, favor inserir um valor correspondente a uma opcao valida");
                        break;

                }
            }
        }
    }
}