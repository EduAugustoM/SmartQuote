using System.ComponentModel.DataAnnotations.Schema; 

namespace Models.Entidades
{
    public class PropostaItem
    {
        public int Id { get; set; }
        public decimal PrecoUnitario { get; set; }

        [ForeignKey("fornecedor")]
        public int idFornecedor { get; set; }
        public Fornecedor? fornecedor { get; set; }

        [ForeignKey("itemCotacao")]
        public int idItemCotacao { get; set; }
        public ItemCotacao? itemCotacao { get; set; }
    }
}