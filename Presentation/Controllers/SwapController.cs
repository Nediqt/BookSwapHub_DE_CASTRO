// Presentation/Controllers/SwapController.cs

using Microsoft.AspNetCore.Mvc;
using Infrastracture.Entities; // Still need Entities for models
using ServiceLayer.Interfaces; // New dependency on the Service interface
using System.Threading.Tasks; // Using async methods

namespace Presentation.Controllers
{
    public class SwapController : Controller
    {
        // ❌ REMOVED: private readonly BookSwapContext _context;
        private readonly ISwapService _swapService; // ✅ ADDED: Dependency on the Service Layer

        // ❌ REMOVED: Dependency on BookSwapContext
        public SwapController(ISwapService swapService) // ✅ ADDED: Dependency Injection of ISwapService
        {
            _swapService = swapService;
        }

        // Changed to async
        public async Task<IActionResult> Index()
        {
            // Now calls the Service Layer instead of _context directly
            var swaps = await _swapService.GetAllSwapsAsync(); 
            return View(swaps);
        }

        // Changed to async
        public async Task<IActionResult> Create()
        {
            // Now calls the Service Layer instead of _context directly
            ViewBag.Users = await _swapService.GetAllUsersAsync();
            ViewBag.Books = await _swapService.GetAllBooksAsync();
            return View();
        }

        [HttpPost]
        // Changed to async
        public async Task<IActionResult> Create(Swap swap)
        {
            if (ModelState.IsValid)
            {
                // Now calls the Service Layer instead of _context.Swaps.Add and SaveChanges
                await _swapService.AddSwapAsync(swap); 
                return RedirectToAction("Index");
            }

            ViewBag.Users = await _swapService.GetAllUsersAsync();
            ViewBag.Books = await _swapService.GetAllBooksAsync();
            return View(swap);
        }

        // Changed to async
        public async Task<IActionResult> Delete(int id)
        {
            // Now calls the Service Layer
            var swap = await _swapService.GetSwapByIdAsync(id); 
            if (swap == null)
                return NotFound();

            return View(swap);
        }

        [HttpPost, ActionName("Delete")]
        // Changed to async
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Now calls the Service Layer
            await _swapService.DeleteSwapAsync(id); 
            return RedirectToAction("Index");
        }
    }
}