using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC1_M.Models
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source = JAGADISH; database = practice; integrated security = true; trustservercertificate = true; ");
        }
    }
    
}
