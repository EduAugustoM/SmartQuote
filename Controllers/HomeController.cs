using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using prova_web2.Models;
using prova_web2.ViewModels;
using Microsoft.EntityFrameworkCore;
using Models.Entidades;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace prova_web2.Controllers;
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = new HomeDashboardViewModel();
        dashboard.CotacoesRecentes = await _context.Cotacoes
            .OrderByDescending(c => c.dataCriacao)
            .Take(5)
            .ToListAsync();

        dashboard.ProdutosCadastrados = await _context.Produtos
            .Take(5)
            .ToListAsync();

        dashboard.FornecedoresCadastrados = await _context.Fornecedores
            .Take(5)
            .ToListAsync();

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
