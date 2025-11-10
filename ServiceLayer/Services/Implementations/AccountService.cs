using ServiceLayer.Interfaces;
using Infrastracture.Entities;
using Microsoft.AspNetCore.Identity; // Provides UserManager and SignInManager
using System.Threading.Tasks;
// Removed: using BookSwap.DTOs; - This layer no longer knows about the UI models

namespace ServiceLayer.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(string email, string password, string name)
        {
            var user = new User 
            {
                UserName = email, 
                Email = email,
                Name = name 
            };
            
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // Sign in the user upon successful registration
                await _signInManager.SignInAsync(user, isPersistent: false);
            }

            return result;
        }

        public async Task<SignInResult> LoginUserAsync(string email, string password, bool rememberMe)
        {
            // Identity method to check password, sign in, and handle lockout
            var result = await _signInManager.PasswordSignInAsync(
                email,
                password,
                rememberMe,  // isPersistent (RememberMe)
                lockoutOnFailure: false); 

            return result;
        }

        public async Task LogoutUserAsync()
        {
            // Identity method to sign the current user out
            await _signInManager.SignOutAsync();
        }
    }
}