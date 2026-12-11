using FS.Store.Core.Extension;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Extensions;
using FS.Store.WebAPI.Areas.Admin.ViewModels;
using FS.Store.WebAPI.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FS.Store.WebAPI.Areas.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class PublicController(AuthHelper authHelper
        , IUserService userService) : Controller
    {
        public IActionResult Login()
        {
            if (User.IsAuthenticated())
                return RedirectToAction("Index", "Home");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userService.FindByEmailAsync(model.Email);

            if (await authHelper.LoginAsync(user, model))
            {
                if (user.MustChangePassword)
                    return RedirectToAction("ChangePassword", "Account", new { Area = "Admin" });

                if (returnUrl.IsNotNullOrEmpty())
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            ModelState.AddModelError(nameof(LoginViewModel.Password), "Senha Incorreta");

            return View(model);
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public new IActionResult BadRequest()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Public", new { Area = "Admin" });
        }
    }
}
