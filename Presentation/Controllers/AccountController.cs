using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Interfaces;
using System.Threading.Tasks;
using BookSwap.DTOs; // This is necessary for the View Models (DTOs)
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        // Dependency Injection: Controller asks for the IAccountService
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // ------------------------------------
        // GET: /Account/Register 
        // ------------------------------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View(); // Renders Views/Account/Register.cshtml
        }

        // ------------------------------------
        // POST: /Account/Register (Handles form submission)
        // ------------------------------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // Security measure
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 💡 MAPPING: Controller extracts raw data and calls the Service Layer
                var result = await _accountService.RegisterUserAsync(
                    model.Email, 
                    model.Password, 
                    model.Name
                );

                if (result.Succeeded)
                {
                    // Redirects to the main page (e.g., Book Index) after successful registration and login
                    return RedirectToAction("Index", "Book"); 
                }

                // If registration failed (e.g., password didn't meet policy)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            
            // If model state is invalid or registration failed, return to the view with errors
            return View(model); 
        }

        // ------------------------------------
        // GET: /Account/Login 
        // ------------------------------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(); // Renders Views/Account/Login.cshtml
        }

        // ------------------------------------
        // POST: /Account/Login (Handles form submission)
        // ------------------------------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 💡 MAPPING: Controller extracts raw data and calls the Service Layer
                var result = await _accountService.LoginUserAsync(
                    model.Email, 
                    model.Password, 
                    model.RememberMe
                );

                if (result.Succeeded)
                {
                    // Redirects after successful login
                    return RedirectToAction("Index", "Book"); 
                }

                ModelState.AddModelError(string.Empty, "Invalid Login Attempt.");
            }
            
            // If model state is invalid or login failed, return to the view with error
            return View(model);
        }

        // ------------------------------------
        // POST: /Account/Logout 
        // ------------------------------------
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutUserAsync();
            return RedirectToAction("Index", "Home"); // Redirect to a public page
        }
    }
}