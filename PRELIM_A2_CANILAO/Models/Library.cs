namespace PRELIM_A2_CANILAO.Models
{
    public class Library
    {
        public string Location { get; set; }
        public List<Book> ListOfBooks { get; set; } = new List<Book>();
        public List<Author> ListOfAuthors { get; set; } = new List<Author>();
        public List<User> ListOfUsers { get; set; } = new List<User>();
    }
}


