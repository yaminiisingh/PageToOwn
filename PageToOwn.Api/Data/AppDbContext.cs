using Microsoft.EntityFrameworkCore;
using PageToOwn.Api.Models;

namespace PageToOwn.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Rental> Rentals { get; set; }

    public DbSet<Users> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasKey(b => b.Id);
        modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired();
        modelBuilder.Entity<Book>().Property(b => b.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Book>().Property(b => b.RentPerDay).HasPrecision(10, 2);
        modelBuilder.Entity<Users>().HasIndex(u => u.Email).IsUnique();
    }
}