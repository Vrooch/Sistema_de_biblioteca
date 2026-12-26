namespace biblioteca.model
{
    internal class Leitor
    {
        internal int LeitorId {get; private set;}
        internal string Nome {get; private set;}
        internal string UltimoNome {get; private set;}
        internal string CPF {get; private set;}
        internal DateTime DataNascimento {get; private set;}
        internal DateTime DataCadastro {get; private set;}
        internal bool Ativo {get; private set;}
    }
}