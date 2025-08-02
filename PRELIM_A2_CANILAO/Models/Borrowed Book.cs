namespace PRELIM_A2_CANILAO.Models
{
    public class BorrowedBook
    {
        public Book Book { get; set; }
        public DateTime DateBorrowed { get; set; }
        public DateTime? DateReturned { get; set; }
    }
}
