using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
// Removed: using BookSwap.DTOs; - DTOs are no longer allowed in this layer

namespace ServiceLayer.Interfaces
{
    public interface IAccountService
    {
        /// <summary>
        /// Registers a new user account using raw data from the Presentation layer.
        /// </summary>
        Task<IdentityResult> RegisterUserAsync(string email, string password, string name);
        
        /// <summary>
        /// Logs a user into the application using raw credentials.
        /// </summary>
        Task<SignInResult> LoginUserAsync(string email, string password, bool rememberMe);
        
        /// <summary>
        /// Signs the current user out of the application.
        /// </summary>
        Task LogoutUserAsync();
    }
}