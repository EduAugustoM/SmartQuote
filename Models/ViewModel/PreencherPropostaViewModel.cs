using System;
using System.Collections.Generic;

namespace Models.ViewModel
{
    public class PreencherPropostaViewModel
    {
        public int IdCotacao { get; set; }
        public string DescricaoCotacao { get; set; }
        public DateTime Prazo { get; set; }
        
        public List<ItemParaPreencherViewModel> Itens { get; set; } = new List<ItemParaPreencherViewModel>();
    }

    public class ItemParaPreencherViewModel
    {
        public int IdItemCotacao { get; set; }
        public string NomeProduto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; } 
    }
}