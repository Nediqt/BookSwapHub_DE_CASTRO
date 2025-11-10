// Presentation/Controllers/UserController.cs

using Microsoft.AspNetCore.Mvc;
using Infrastracture.Entities; 
using ServiceLayer.Interfaces; // New dependency on the Service interface
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class UserController : Controller
    {
        // ❌ REMOVED: private readonly BookSwapContext _context;
        private readonly IUserService _userService; // ✅ ADDED: Dependency on the Service Layer

        // ❌ REMOVED: Dependency on BookSwapContext
        public UserController(IUserService userService) // ✅ ADDED: Dependency Injection of IUserService
        {
            _userService = userService;
        }

        // GET: /User
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        // GET: /User/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            if (ModelState.IsValid)
            {
                await _userService.AddUserAsync(user);
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: /User/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: /User/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            if (ModelState.IsValid)
            {
                // Note: EF Update requires tracking an entity or using the Update method. 
                // Using the UpdateUserAsync method from the service handles this.
                await _userService.UpdateUserAsync(user);
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: /User/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: /User/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _userService.DeleteUserAsync(id);
            return RedirectToAction("Index");
        }
    }
}