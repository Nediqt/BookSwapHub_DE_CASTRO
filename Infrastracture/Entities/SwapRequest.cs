namespace Infrastracture.Entities
{
    public class SwapRequest
    {
        public int Id { get; set; }
        public int RequestedBookId { get; set; }
        public Book? RequestedBook { get; set; }

        public int OfferedBookId { get; set; }
        public Book? OfferedBook { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
    }
}