using System.ComponentModel.DataAnnotations.Schema; // <--- NÃO ESQUEÇA

namespace Models.Entidades
{
    public class ItemCotacao
    {
        public int Id { get; set; }
        public int Quantidade { get; set; }

        [ForeignKey("cotacao")]
        public int idCotacao { get; set; }
        public Cotacao? cotacao { get; set; }

        [ForeignKey("produto")]
        public int idProduto { get; set; }
        public Produto? produto { get; set; }
    }
}