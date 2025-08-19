using System.Security.Claims;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _auth;

        public AccountController(IAuthService auth) { _auth = auth; }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var dto = new RegisterDto
            {
                Username = vm.Username,
                Email = vm.Email,
                FullName = vm.FullName,
                Password = vm.Password,
                Role = vm.Role,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };

            var (ok, errors, user) = await _auth.RegisterAsync(dto);
            if (!ok)
            {
                foreach (var e in errors) ModelState.AddModelError("", e);
                return View(vm);
            }

            // Auto login after register
            await SignInAsync(user!, vm.Username, user!.Role);
            return RedirectToAction("Dashboard", "Home");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(vm);

            var (ok, err, user) = await _auth.LoginAsync(new LoginDto
            {
                Username = vm.Username,
                Password = vm.Password,
                RememberMe = vm.RememberMe,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            });

            if (!ok)
            {
                ModelState.AddModelError("", err ?? "Login failed");
                return View(vm);
            }

            await SignInAsync(user!, vm.Username, user!.Role, vm.RememberMe);
            return Redirect(string.IsNullOrWhiteSpace(returnUrl) ? Url.Action("Dashboard", "Home")! : returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => Content("Access denied.");

        private async Task SignInAsync(Ecommerce.Application.DTOs.UserDto user, string username, string role, bool remember = false)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = remember });
        }
    }
}
