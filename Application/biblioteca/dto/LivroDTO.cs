namespace biblioteca.dto
{
    internal class LivroDTO
    {
        internal int? LivroId {get; set;}
        internal string? Titulo {get; set;}
        internal string? Autor {get; set;}
        internal string? Editora {get; set;}
        internal string? Categoria {get; set;}
        internal DateTime? DataCadastro {get; set;}
        internal bool? Ativo {get; set;}
    }
}