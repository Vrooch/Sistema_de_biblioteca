using biblioteca.dto;

namespace biblioteca.service.interfaces
{
    internal interface ILivroService
    {
        public void CadastrarLivro(LivroDTO novoLivro);
        public void InativarLivro(int id);
        public LivroDTO PegarDadosDoLivroPorId(int id);
        public void AlterarDadosLivro(LivroDTO dadosNovos, LivroDTO dadosOriginais);
        public List<LivroDTO> FiltrarLivros(LivroDTO dadosPesquisa);
    }
}