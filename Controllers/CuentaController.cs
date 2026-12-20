using System.Security.Claims;
using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public CuentaController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", User.IsInRole("CLIENTE") ? "Portal" : "Home");
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid) return View(modelo);

            var usuario = await _context.Usuarios.SingleOrDefaultAsync(x => x.Username == modelo.Username && x.Estado);
            if (usuario == null || _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, modelo.Password)
                == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
                return View(modelo);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };
            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad), new AuthenticationProperties { IsPersistent = false });

            if (!string.IsNullOrWhiteSpace(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
                return Redirect(modelo.ReturnUrl);
            return RedirectToAction("Index", usuario.Rol == "CLIENTE" ? "Portal" : "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous, HttpGet]
        public IActionResult Registro() => View();

        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(string username, string password)
        {
            if(User.Identity?.IsAuthenticated == true) return RedirectToAction("Index","Portal");
            username = (username ?? "").Trim();
            if(!System.Text.RegularExpressions.Regex.IsMatch(username, @"\A[a-zA-Z0-9_.-]{4,50}\z") || password == null || password.Length < 8 || password.Length > 128)
            { ViewBag.Error="Usuario de 4 a 50 caracteres y contraseña de 8 a 128 caracteres."; return View(); }
            var u=new Usuario { Username=username, Rol="CLIENTE", Estado=true };
            u.PasswordHash=_passwordHasher.HashPassword(u,password);
            _context.Usuarios.Add(u);
            try { await _context.SaveChangesAsync(); } catch(DbUpdateException) { ViewBag.Error="No se pudo registrar. Elige otro usuario."; return View(); }
            return RedirectToAction(nameof(Login),new {returnUrl="/Portal"});
        }

        [Authorize, HttpGet]
        public IActionResult Clave() => View();
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Clave(string actual,string nueva)
        {
            var u=await _context.Usuarios.SingleAsync(x=>x.Username==User.Identity!.Name);
            if(actual==null || nueva==null || nueva.Length<8 || nueva.Length>128 || _passwordHasher.VerifyHashedPassword(u,u.PasswordHash,actual)==PasswordVerificationResult.Failed)
            { ViewBag.Error="Revisa la contraseña actual y la nueva (8 a 128 caracteres)."; return View(); }
            u.PasswordHash=_passwordHasher.HashPassword(u,nueva); await _context.SaveChangesAsync();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
        [AllowAnonymous]
        public IActionResult AccesoDenegado() => View();
    }
}
