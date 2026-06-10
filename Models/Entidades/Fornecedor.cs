namespace Models.Entidades
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string nomeFornecedor { get; set; } = string.Empty;
        public string cnpj { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string senha { get; set; } = string.Empty;
    }
}