namespace Models.Entidades
{
    public class Cotacao
    {
        public int Id { get; set; }
        public DateTime dataCriacao { get; set; }
        public DateTime prazo { get; set; }
        public bool status { get; set; }
        public string descricao { get; set; } = string.Empty;
        public ICollection<ItemCotacao> Itens { get; set; } = new List<ItemCotacao>();
    }
}