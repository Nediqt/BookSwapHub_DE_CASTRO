using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastracture.Entities
{
    public class Swap
    {
        [Key]
        public int Id { get; set; }

        public int BookId { get; set; }
        public string UserId { get; set; }
        
        // Navigation properties
        [ForeignKey("BookId")]
        public Book Book { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        // Optional fields
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";
    }
}