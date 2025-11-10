// ServiceLayer/Services/Implementations/SwapService.cs

using ServiceLayer.Interfaces;
using Infrastracture; // Access to BookSwapContext
using Infrastracture.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceLayer.Services.Implementations
{
    // Note: You may need to create this new file and class
    public class SwapService : ISwapService
    {
        private readonly BookSwapContext _context;

        public SwapService(BookSwapContext context)
        {
            _context = context;
        }

        // Implementation of interface methods:
        
        public async Task<List<Swap>> GetAllSwapsAsync()
        {
            return await _context.Swaps
                .Include(s => s.Book)
                .Include(s => s.User)
                .ToListAsync();
        }

        public async Task<Swap> GetSwapByIdAsync(int id)
        {
            return await _context.Swaps.FindAsync(id);
        }

        public async Task AddSwapAsync(Swap swap)
        {
            _context.Swaps.Add(swap);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSwapAsync(int id)
        {
            var swap = await _context.Swaps.FindAsync(id);
            if (swap != null)
            {
                _context.Swaps.Remove(swap);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.ToListAsync();
        }
    }
}