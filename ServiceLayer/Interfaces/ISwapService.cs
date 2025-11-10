// ServiceLayer/Interfaces/ISwapService.cs

using Infrastracture.Entities; // Assuming your Entities are in the Infrastructure layer
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceLayer.Interfaces
{
    public interface ISwapService
    {
        Task<List<Swap>> GetAllSwapsAsync();
        Task AddSwapAsync(Swap swap);
        Task<Swap> GetSwapByIdAsync(int id);
        Task DeleteSwapAsync(int id);

        // Helper methods for your ViewBag data
        Task<List<User>> GetAllUsersAsync();
        Task<List<Book>> GetAllBooksAsync();
    }
}