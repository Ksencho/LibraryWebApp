using Microsoft.EntityFrameworkCore;

namespace ClassLibrary
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<BorrowedBook> BorrowedBooks { get; set; }

        //public LibraryContext()
        //{
        //     Database.EnsureCreated(); 
        //}

        public LibraryContext(DbContextOptions<LibraryContext> options)
     : base(options)
        {
            Database.EnsureCreated();
        }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
        //                           ?? "Host=localhost;Port=5432;Database=Book;Username=postgres;Password=0000";
        //    optionsBuilder.UseNpgsql(connectionString);
        //}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BorrowedBook>()
                .HasKey(bb => new { bb.BookId, bb.ReaderId, bb.BorrowDate });

            modelBuilder.Entity<BorrowedBook>()
                .HasOne(bb => bb.Book)
                .WithMany(b => b.BorrowedBooks)
                .HasForeignKey(bb => bb.BookId);

            modelBuilder.Entity<BorrowedBook>()
                .HasOne(bb => bb.Reader)
                .WithMany(r => r.BorrowedBooks)
                .HasForeignKey(bb => bb.ReaderId);
        }

    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string ISBN { get; set; }
        public int LibraryId { get; set; }  
        public Library Library { get; set; }
        public ICollection<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
    }

    public class Reader
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly MembershipDate { get; set; }
        public ICollection<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
    }

    public class Library
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly OpeningDate { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    [PrimaryKey (nameof(BookId), nameof(ReaderId), nameof(BorrowDate))] 
    public class BorrowedBook
    {
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int ReaderId { get; set; }
        public Reader Reader { get; set; }

        public DateOnly BorrowDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
    }

}
