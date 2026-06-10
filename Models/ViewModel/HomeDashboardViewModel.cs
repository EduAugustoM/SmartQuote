using Models.Entidades; 
using System.Collections.Generic;

namespace prova_web2.ViewModels
{
    public class HomeDashboardViewModel
    {
        public List<Cotacao> CotacoesRecentes { get; set; } = new();
        public List<Produto> ProdutosCadastrados { get; set; } = new();
        public List<Fornecedor> FornecedoresCadastrados { get; set; } = new();
    }
}