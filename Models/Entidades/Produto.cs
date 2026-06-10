namespace Models.Entidades
{
    public class Produto
    {
        public int Id { get; set; }
        public string nome { get; set; } = string.Empty;
        public string descricao { get; set; } = string.Empty;
        public int unidade { get; set; }
    }
}