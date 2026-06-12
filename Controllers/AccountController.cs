using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BarberCRM.Models;
using BarberCRM.Data;
using System.Threading.Tasks;
using System;
using System.Security.Claims;

namespace BarberCRM.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "E-mail e senha são obrigatórios.");
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user.UserName ?? string.Empty, password, rememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string nomeEmpresa, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(nomeEmpresa))
                ModelState.AddModelError(string.Empty, "O nome da barbearia é obrigatório.");

            if (string.IsNullOrWhiteSpace(email))
                ModelState.AddModelError(string.Empty, "O e-mail é obrigatório.");

            if (string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError(string.Empty, "A senha é obrigatória.");

            if (password != confirmPassword)
                ModelState.AddModelError(string.Empty, "As senhas não coincidem.");

            if (!ModelState.IsValid)
                return View();

            Empresa? empresa = null;
            try
            {
                empresa = new Empresa
                {
                    Nome = nomeEmpresa.Trim(),
                    CNPJ = "",
                    WhatsApp = "",
                    Email = email.Trim(),
                    Plano = "Basic",
                    DataCadastro = DateTime.Now,
                    Status = "Ativo",
                    MRR = 0m
                };

                _context.Empresas.Add(empresa);
                await _context.SaveChangesAsync();

                var user = new ApplicationUser
                {
                    UserName = email.Trim(),
                    Email = email.Trim(),
                    EmpresaId = empresa.Id
                };

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await _userManager.AddClaimAsync(user, new Claim("EmpresaId", empresa.Id.ToString()));

                    if (!await _roleManager.RoleExistsAsync("BarbeariaAdmin"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("BarbeariaAdmin"));
                    }

                    await _userManager.AddToRoleAsync(user, "BarbeariaAdmin");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                _context.Empresas.Remove(empresa);
                await _context.SaveChangesAsync();

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            catch (Exception)
            {
                if (empresa != null && empresa.Id > 0)
                {
                    _context.Empresas.Remove(empresa);
                    await _context.SaveChangesAsync();
                }
                ModelState.AddModelError(string.Empty, "Não foi possível concluir o registro. Tente novamente.");
            }

            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
