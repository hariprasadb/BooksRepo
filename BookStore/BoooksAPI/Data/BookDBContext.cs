using Microsoft.EntityFrameworkCore;

namespace BoooksAPI.Data
{
    public class BookDBContext : DbContext 
    {
        public BookDBContext( DbContextOptions options) :base(options) 
        { 
        
        }
        public DbSet<Book> Books { get; set; }
      
    }
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Author { get; set; }
        public int Price { get; set; }
        public string Publication { get; set; }


    }
}
