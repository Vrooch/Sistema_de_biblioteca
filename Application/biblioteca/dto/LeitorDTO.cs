namespace biblioteca.dto
{
    internal class LeitorDTO
    {
        internal int? LeitorId {get; set;}
        internal string? Nome {get; set;}
        internal string? UltimoNome {get; set;}
        internal string? CPF {get; set;}
        internal DateTime? DataNascimento {get; set;}
        internal DateTime? DataCadastro {get; set;}
        internal bool? Ativo {get; set;}
    }
}