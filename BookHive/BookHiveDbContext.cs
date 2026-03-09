using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive;

public class BookHiveDbContext : DbContext
{
    //Entities
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    // Database configuration
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString =
            "Server=romaric-thibault.fr;" + 
            "Database=BookHive;" + 
            "User Id=enzo;" +
            "Password=Onto9-Cage-Afflicted;" +
            "TrustServerCertificate=true;";

        optionsBuilder.UseSqlServer(connectionString);
    }
    
    // Models customization
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasMany(x => x.Reviews)
            .WithOne(x => x.Book)
            .OnDelete(DeleteBehavior.ClientCascade);
        
        modelBuilder.Entity<Review>()
            .HasIndex(x => new {x.BookId, x.MemberId})
            .IsUnique();
    }
}