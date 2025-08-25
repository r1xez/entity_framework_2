using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public List<Author> Authors { get; set; } = new();
}

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();
}

public class LibraryContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=library.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Authors)
            .WithMany(a => a.Books)
            .UsingEntity(j => j.ToTable("BookAuthors"));
    }
}

class Program
{
    static void Main()
    {
        using (var db = new LibraryContext())
        {
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            var author1 = new Author { Name = "George Orwell" };
            var author2 = new Author { Name = "J.K. Rowling" };
            var author3 = new Author { Name = "Stephen King" };

            var book1 = new Book { Title = "1984", Authors = new List<Author> { author1 } };
            var book2 = new Book { Title = "Harry Potter", Authors = new List<Author> { author2 } };
            var book3 = new Book { Title = "The Shining", Authors = new List<Author> { author3 } };
            var book4 = new Book { Title = "Collaboration", Authors = new List<Author> { author1, author2 } };

            db.Books.AddRange(book1, book2, book3, book4);
            db.SaveChanges();
        }

        using (var db = new LibraryContext())
        {
            Console.WriteLine("Books by George Orwell:");
            var orwellBooks = db.Books
                .Where(b => b.Authors.Any(a => a.Name == "George Orwell"))
                .ToList();
            foreach (var b in orwellBooks)
                Console.WriteLine(b.Title);

            Console.WriteLine("\nAuthors of 'Collaboration':");
            var collabAuthors = db.Authors
                .Where(a => a.Books.Any(b => b.Title == "Collaboration"))
                .ToList();
            foreach (var a in collabAuthors)
                Console.WriteLine(a.Name);
        }
    }
}
