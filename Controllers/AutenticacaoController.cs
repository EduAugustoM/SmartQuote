using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models.ViewModel;

namespace prova_web2.Controllers
{
    public class AutenticacaoController : Controller
    {
        private readonly AppDbContext _context;

        public AutenticacaoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Exibe a tela de Login (Painel Duplo)
        public IActionResult Login(string ReturnUrl = "/")
        {
            ViewData["ReturnUrl"] = ReturnUrl;
            return View();
        }

        // POST: Login do ADMINISTRADOR
        [HttpPost]
        public async Task<IActionResult> LoginAdmin(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View("Login", model);

            var admin = await _context.Administradores
                .FirstOrDefaultAsync(a => a.email == model.Email);

            if (admin != null && PasswordHasher.VerifyPassword(model.Senha, admin.senha))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.nomeAdmin),
                    new Claim(ClaimTypes.Email, admin.email),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim("Id", admin.Id.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Cotacoes");
            }

            ModelState.AddModelError(string.Empty, "Admin: Usuário ou senha inválidos.");
            return View("Login", model);
        }

        // POST: Login do FORNECEDOR
        [HttpPost]
        public async Task<IActionResult> LoginFornecedor(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View("Login", model);

            var fornecedor = await _context.Fornecedores
                .FirstOrDefaultAsync(f => f.email == model.Email);

            if (fornecedor != null && PasswordHasher.VerifyPassword(model.Senha, fornecedor.senha))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, fornecedor.nomeFornecedor),
                    new Claim(ClaimTypes.Email, fornecedor.email),
                    new Claim(ClaimTypes.Role, "Fornecedor"),
                    new Claim("Id", fornecedor.Id.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "PortalFornecedor"); 
            }

            ModelState.AddModelError(string.Empty, "Fornecedor: Usuário ou senha inválidos.");
            return View("Login", model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
}