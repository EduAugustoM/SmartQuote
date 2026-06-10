using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Models.Entidades;
using Models.ViewModel;
using Microsoft.AspNetCore.Authorization;

namespace prova_web2.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CotacoesController : Controller
    {
        private readonly AppDbContext _context;

        public CotacoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cotacoes 
        public async Task<IActionResult> Index()
        {
            return View(await _context.Cotacoes.ToListAsync());
        }

        // GET: Cotacoes/Create 
        public async Task<IActionResult> Create()
        {
            var produtosDisponiveis = await _context.Produtos.ToListAsync();
            var viewModel = new CriarCotacaoViewModel();

            foreach (var produto in produtosDisponiveis)
            {
                viewModel.Produtos.Add(new ProdutoParaCotarViewModel
                {
                    IdProduto = produto.Id,
                    Nome = produto.nome,
                    Unidade = produto.unidade
                });
            }

            return View(viewModel); 
        }

        // POST: Cotacoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CriarCotacaoViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var cotacao = new Cotacao
            {
                descricao = viewModel.Descricao,
                prazo = viewModel.Prazo,
                dataCriacao = DateTime.Now,
                status = true 
            };

            _context.Cotacoes.Add(cotacao);
            await _context.SaveChangesAsync(); 

            foreach (var itemVM in viewModel.Produtos.Where(p => p.Selecionado && p.Quantidade > 0))
            {
                var itemCotacao = new ItemCotacao
                {
                    idCotacao = cotacao.Id, 
                    idProduto = itemVM.IdProduto,
                    Quantidade = itemVM.Quantidade
                };
                _context.ItensCotacao.Add(itemCotacao);
            }

            await _context.SaveChangesAsync(); 

            return RedirectToAction(nameof(Index));
        }

        // GET: Cotacoes/Resultado
        public async Task<IActionResult> Resultado(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cotacao = await _context.Cotacoes.FindAsync(id);
            if (cotacao == null)
            {
                return NotFound();
            }

            var propostasItens = await _context.PropostasItens
                .Include(p => p.itemCotacao) 
                .Include(p => p.fornecedor)
                .Where(p => p.itemCotacao.idCotacao == id)
                .ToListAsync();

            var totaisPorFornecedor = propostasItens
                .GroupBy(p => p.fornecedor)
                .Select(grupo => new PropostaTotalViewModel
                {
                    NomeFornecedor = grupo.Key.nomeFornecedor,
                    ValorTotal = grupo.Sum(item => item.PrecoUnitario * item.itemCotacao.Quantidade)
                })
                .OrderBy(g => g.ValorTotal)
                .Take(3) 
                .ToList();

            var viewModel = new ResultadoCotacaoViewModel
            {
                Cotacao = cotacao,
                MelhoresPropostas = totaisPorFornecedor
            };

            return View(viewModel);
        }

        public IActionResult Details(int? id)
        {
            return RedirectToAction(nameof(Resultado), new { id = id });
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cotacao = await _context.Cotacoes
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (cotacao == null) return NotFound();

            return View(cotacao);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cotacao = await _context.Cotacoes.FindAsync(id);
            if (cotacao != null)
            {
                _context.Cotacoes.Remove(cotacao);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}