using DomainModel;
using Microsoft.EntityFrameworkCore;

namespace Store.Api.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data
            modelBuilder.Entity<Book>().HasData(
                new Book 
                { 
                    Id = 1, 
                    Title = "The Great Gatsby", 
                    Author = "F. Scott Fitzgerald", 
                    ISBN = "978-0-7432-7356-5", 
                    Description = "A classic American novel" 
                },
                new Book 
                { 
                    Id = 2, 
                    Title = "To Kill a Mockingbird", 
                    Author = "Harper Lee", 
                    ISBN = "978-0-06-112008-4", 
                    Description = "A gripping tale of racial injustice" 
                },
                new Book 
                { 
                    Id = 3, 
                    Title = "1984", 
                    Author = "George Orwell", 
                    ISBN = "978-0-452-28423-4", 
                    Description = "Dystopian social science fiction" 
                }
            );
        }
    }
}
