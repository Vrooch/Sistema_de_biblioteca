using biblioteca.dto;

namespace biblioteca.service.interfaces
{
    internal interface ILivroService
    {
        public void CadastrarLivro(CadastrarLivroDTO novoLivro);
        public void InativarLivro(int id);
        public LivroDTO PegarDadosDoLivroPorId(int id);
        public void AlterarDadosLivro(LivroDTO dadosNovos, LivroDTO dadosOriginais);
    }
}