namespace CodeFirstMVC1_M.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }

        public IList<Book> Books { get; set; }
    }
}
