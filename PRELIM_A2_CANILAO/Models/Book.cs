namespace PRELIM_A2_CANILAO.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public string Genre { get; set; }  // New property
        public bool IsBorrowed { get; set; } = false;
    }
}