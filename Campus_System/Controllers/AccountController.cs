using Campus_System.Data;
using Campus_System.Models.UserModels;
using Campus_System.Services.Interfaces;
using Campus_System.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using System.Security.Claims;

namespace Campus_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ApplicationDBContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAccountService accountService, ApplicationDBContext context, ILogger<AccountController> logger)
        {
            _accountService = accountService;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel registerView)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(registerView);

                var result = await _accountService.RegisterAsync(registerView);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Registration successful! Please login.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("", result.Message);
                return View(registerView);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", registerView.Email);
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                return View(registerView);
            }
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> IsEmailAvailable(string Email)
        {
            if (!_context.User.Any(e => e.Email == Email))
            {
                return Json("Please enter incorrect email");
            }
            else
            {
                return Json(true);
            }
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login (LoginViewModel loginViewModel, string returnUrl)
        {
            var result = await _accountService.LoginAsync(loginViewModel);
            try
            {
                if (result.Success)
                {
                    var claims = new[]
                    {
                        new Claim(ClaimTypes.Email, loginViewModel.Email),
                        new Claim(ClaimTypes.Role, result.Role),
                        new Claim(ClaimTypes.NameIdentifier, result.UserId.ToString())
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        return Redirect(returnUrl);

                    return RedirectToAction("Index", "Profile");
                }
                ModelState.AddModelError("", result.Message);
                return View(loginViewModel);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", loginViewModel.Email);
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                return View(loginViewModel);
            }
        }

        [ActionName("Logout")]
        public async Task<IActionResult> LogoutUserAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
