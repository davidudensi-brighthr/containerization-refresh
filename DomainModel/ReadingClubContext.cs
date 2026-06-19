using Microsoft.EntityFrameworkCore;

namespace DomainModel
{
    public class ReadingClubContext : DbContext
    {
        public ReadingClubContext(DbContextOptions<ReadingClubContext> options) 
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
    }
}
