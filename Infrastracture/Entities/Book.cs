namespace Infrastracture.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public bool IsAvailable { get; set; } = true;

        // New: reference to owner
        public string? UserId { get; set; }
        public User? Owner { get; set; }
    }
}