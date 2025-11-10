using Infrastracture.Entities;
using Microsoft.EntityFrameworkCore;
// 💡 NEW USING: Required for IdentityDbContext
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 

namespace Infrastracture
{
    // 💡 CRITICAL CHANGE: Inherit from IdentityDbContext, specifying your custom User entity
    public class BookSwapContext : IdentityDbContext<User>
    {
        // ❌ REMOVED: DbSet<User> is now handled automatically by IdentityDbContext

        public DbSet<Book> Books { get; set; }
        public DbSet<Swap> Swaps { get; set; }


        public BookSwapContext(DbContextOptions<BookSwapContext> options)
            : base(options)
        {
        }
        
        // 💡 NEW METHOD: Needed to correctly configure the default Identity tables
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // IMPORTANT: This call must be the first line in this method
            base.OnModelCreating(builder); 

            // Any custom configurations or seed data should go here
        }
    }
}