using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.Entidades;
using Models.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace prova_web2.Controllers
{
    [Authorize(Roles = "Fornecedor")]
    public class PortalFornecedorController : Controller
    {
        private readonly AppDbContext _context;

        public PortalFornecedorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cotacoesAbertas = await _context.Cotacoes
                .Where(c => c.status == true && c.prazo >= DateTime.Now)
                .OrderBy(c => c.prazo)
                .ToListAsync();
            
            return View(cotacoesAbertas);
        }

        // GET: Preencher
        [HttpGet]
        public async Task<IActionResult> Preencher(int? id)
        {
            if (id == null) return NotFound();
            var cotacao = await _context.Cotacoes.FindAsync(id);
            if (cotacao == null) return NotFound();

            var itensDoBanco = await _context.ItensCotacao
                .Include(i => i.produto)
                .Where(i => i.idCotacao == id)
                .ToListAsync();

            var viewModel = new PreencherPropostaViewModel
            {
                IdCotacao = cotacao.Id,
                DescricaoCotacao = cotacao.descricao,
                Prazo = cotacao.prazo,
                Itens = new List<ItemParaPreencherViewModel>()
            };

            foreach (var item in itensDoBanco)
            {
                viewModel.Itens.Add(new ItemParaPreencherViewModel
                {
                    IdItemCotacao = item.Id,
                    NomeProduto = item.produto?.nome ?? "Produto",
                    Quantidade = item.Quantidade,
                    PrecoUnitario = 0
                });
            }

            return View(viewModel);
        }

        // POST: Preencher
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Preencher(PreencherPropostaViewModel viewModel)
        {
            var idClaim = User.FindFirst("Id")?.Value;
            
            if (string.IsNullOrEmpty(idClaim))
            {
                return RedirectToAction("Login", "Autenticacao");
            }

            int idFornecedorLogado = int.Parse(idClaim); 

            if (viewModel.Itens != null)
            {
                foreach (var itemTela in viewModel.Itens)
                {
                    if (itemTela.PrecoUnitario > 0 && itemTela.IdItemCotacao > 0)
                    {
                        var proposta = new PropostaItem
                        {
                            idFornecedor = idFornecedorLogado,
                            idItemCotacao = itemTela.IdItemCotacao, 
                            PrecoUnitario = itemTela.PrecoUnitario
                        };
                        _context.PropostasItens.Add(proposta);
                    }
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}