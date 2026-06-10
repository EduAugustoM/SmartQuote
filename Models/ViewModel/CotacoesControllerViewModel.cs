namespace Models.ViewModel
{
    using Models.Entidades;
    using System.Collections.Generic;

    public class CriarCotacaoViewModel
    {
        public string Descricao { get; set; }
        public DateTime Prazo { get; set; }
        public List<ProdutoParaCotarViewModel> Produtos { get; set; } = new();
    }

    public class ProdutoParaCotarViewModel
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; }
        public int Unidade { get; set; } 
        public bool Selecionado { get; set; } 
        public int Quantidade { get; set; }  
    }

    public class ResultadoCotacaoViewModel
    {
        public Cotacao Cotacao { get; set; }
        public List<PropostaTotalViewModel> MelhoresPropostas { get; set; } = new();
    }

    public class PropostaTotalViewModel
    {
        public string NomeFornecedor { get; set; }
        public decimal ValorTotal { get; set; }
    }
}