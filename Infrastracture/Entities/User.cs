// Add this new using statement for Identity
using Microsoft.AspNetCore.Identity; 
using System.Collections.Generic; // Ensure this is present for List

namespace Infrastracture.Entities
{
    // 💡 CRITICAL CHANGE: Inherit from IdentityUser.
    // This automatically provides properties for Id (string), Email, UserName, and Password Hash.
    public class User : IdentityUser 
    {
        // ❌ REMOVED: public int Id { get; set; } 
        //    (IdentityUser provides a string Id)
        
        // ❌ REMOVED: public string Email { get; set; } = ""; 
        //    (IdentityUser already has an Email property)

        // The Name property is kept as it's likely used for display purposes:
        public string Name { get; set; } = "";
        
        // Navigation properties remain the same:
        public List<Book>? Books { get; set; }
        public List<Swap>? Swaps { get; set; } // Assuming you also need Swaps navigation here
    }
}