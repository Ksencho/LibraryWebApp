using Microsoft.EntityFrameworkCore;
using ClassLibrary;

namespace LibraryManagement
{
    public class Program
    {

        public static void Main(string[] args)
        {
            using var context = new LibraryContext();
           
            while (true)
            {
                Console.WriteLine("\n--- Library Management System ---");
                Console.WriteLine("1. Manage Books");
                Console.WriteLine("2. Manage Readers");
                Console.WriteLine("3. Manage Libraries");
                Console.WriteLine("4. Manage Borrowed Books");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BookMenu(context);
                        break;
                    case "2":
                        ReaderMenu(context);
                        break;
                    case "3":
                        LibraryMenu(context);
                        break;
                    case "4":
                        BorrowedBooksMenu(context);
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

    private static void BookMenu(LibraryContext context)
    {
        Console.WriteLine("\n--- Manage Books ---");
        Console.WriteLine("1. Add Book");
        Console.WriteLine("2. View All Books");
        Console.WriteLine("3. Update Book");
        Console.WriteLine("4. Delete Book");
        Console.Write("Select an option: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.Write("Enter Title: ");
                var title = Console.ReadLine();
                Console.Write("Enter Author: ");
                var author = Console.ReadLine();
                Console.Write("Enter Year: ");
                var year = int.Parse(Console.ReadLine()!);
                Console.Write("Enter ISBN: ");
                var isbn = Console.ReadLine();
                Console.Write("Enter Library ID: ");
                var libraryIdInput = Console.ReadLine();
            
                if (int.TryParse(libraryIdInput, out int libraryId))
                {
                    var library = context.Libraries.Find(libraryId); 

                    if (library == null)
                    {
                        Console.WriteLine("Library not found.");
                        break;
                    }

                    context.Books.Add(new Book
                    {
                        Title = title,
                        Author = author,
                        Year = year,
                        ISBN = isbn,
                        LibraryId = libraryId 
                    });

                    context.SaveChanges();
                    Console.WriteLine("Book added successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid Library ID.");
                }
                break;

            case "2":
                var books = context.Books.ToList();
                Console.WriteLine("--- Books ---");
                foreach (var book in books)
                    Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}, Year: {book.Year}, ISBN: {book.ISBN}, Library ID: {book.LibraryId}");
                break;

                case "3":
                    var bookId = GetIdValid("Enter Book ID to update: ");
                    var bookToUpdate = context.Books.Find(bookId);
                    if (bookToUpdate == null)
                    {
                        Console.WriteLine("Book not found.");
                        break;
                    }

                    Console.Write("Enter new Title: ");
                    bookToUpdate.Title = Console.ReadLine();

                    Console.Write("Enter new Author: ");
                    bookToUpdate.Author = Console.ReadLine();

                    Console.Write("Enter new Year: ");
                    bookToUpdate.Year = int.Parse(Console.ReadLine()!);

                    Console.Write("Enter new ISBN: ");
                    bookToUpdate.ISBN = Console.ReadLine();

                    Console.Write("Enter new Library ID (Leave empty to keep the current library): ");
                    var libraryIdInp = Console.ReadLine();

                    if ((!string.IsNullOrEmpty(libraryIdInp) && int.TryParse(libraryIdInp, out int newLibraryId)))
                    {
                        var library = context.Libraries.Find(newLibraryId);
                        if (library == null)
                        {
                            Console.WriteLine("Library not found.");
                            break;
                        }
                        bookToUpdate.LibraryId = newLibraryId; 
                    }

                    context.SaveChanges();
                    Console.WriteLine("Book updated successfully.");
                    break;

                case "4":
                var bookIdToDelete = GetIdValid("Enter Book ID to delete: ");
                var bookToDelete = context.Books.Find(bookIdToDelete);
                if (bookToDelete == null)
                {
                    Console.WriteLine("Book not found.");
                    break;
                }
                context.Books.Remove(bookToDelete);
                context.SaveChanges();
                Console.WriteLine("Book deleted successfully.");
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }

        private static void ReaderMenu(LibraryContext context)
        {
            Console.WriteLine("\n--- Manage Readers ---");
            Console.WriteLine("1. Add Reader");
            Console.WriteLine("2. View All Readers");
            Console.WriteLine("3. Update Reader");
            Console.WriteLine("4. Delete Reader");
            Console.Write("Select an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Reader Name: ");
                    var name = Console.ReadLine();
                    var membershipDate = GetDateValid("Enter Membership Date (yyyy-mm-dd): ");
                    if (membershipDate == default) 
                    {
                        break;
                    }
                    context.Readers.Add(new Reader { Name = name, MembershipDate = membershipDate });
                    context.SaveChanges();
                    Console.WriteLine("Reader added successfully.");
                    break;
                case "2":
                    var readers = context.Readers.ToList();
                    Console.WriteLine("--- Readers ---");
                    foreach (var reader in readers)
                        Console.WriteLine($"ID: {reader.Id}, Name: {reader.Name}, Membership Date: {reader.MembershipDate:yyyy-MM-dd}");
                    break;
                case "3":
                    var readerId = GetIdValid("Enter Reader ID to update: ");
                    var readerToUpdate = context.Readers.Find(readerId);
                    if (readerToUpdate == null)
                    {
                        Console.WriteLine("Reader not found.");
                        break;
                    }
                    Console.Write("Enter new Name: ");
                    readerToUpdate.Name = Console.ReadLine();
                    readerToUpdate.MembershipDate = GetDateValid("Enter Membership Date (yyyy-mm-dd): ");
                    if (readerToUpdate.MembershipDate == default) 
                    {
                        break;
                    }
                    context.SaveChanges();
                    Console.WriteLine("Reader updated successfully.");
                    break;
                case "4":
                    var readerIdToDelete = GetIdValid("Enter Reader ID to delete: ");
                    var readerToDelete = context.Readers.Find(readerIdToDelete);
                    if (readerToDelete == null)
                    {
                        Console.WriteLine("Reader not found.");
                        break;
                    }
                    context.Readers.Remove(readerToDelete);
                    context.SaveChanges();
                    Console.WriteLine("Reader deleted successfully.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        private static void LibraryMenu(LibraryContext context)
        {
            Console.WriteLine("\n--- Manage Library ---");
            Console.WriteLine("1. Add Library");
            Console.WriteLine("2. View All Libraries");
            Console.WriteLine("3. Update Library");
            Console.WriteLine("4. Delete Library");
            Console.Write("Select an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter Library Name: ");
                    var name = Console.ReadLine();
                    var openingDate = GetDateValid("Enter Opening Date (yyyy-mm-dd): ");
                    if (openingDate == default)
                    {
                        break;
                    }
                    context.Libraries.Add(new Library { Name = name, OpeningDate = openingDate });
                    context.SaveChanges();
                    Console.WriteLine("Library added successfully.");
                    break;
                case "2":
                    var Libraries = context.Libraries.ToList();
                    Console.WriteLine("--- Libraries ---");
                    foreach (var library in Libraries)
                        Console.WriteLine($"ID: {library.Id}, Name: {library.Name}, Opening Date: {library.OpeningDate:yyyy-MM-dd}");
                    break;
                case "3":
                    var libraryId = GetIdValid("Enter Library ID to update: ");
                    var libraryToUpdate = context.Libraries.Find(libraryId);
                    if (libraryToUpdate == null)
                    {
                        Console.WriteLine("Library not found.");
                        break;
                    }
                    Console.Write("Enter new Name: ");
                    libraryToUpdate.Name = Console.ReadLine();
                    libraryToUpdate.OpeningDate = GetDateValid("Enter new Opening Date (yyyy-mm-dd): ");
                    if (libraryToUpdate.OpeningDate == default)
                    {
                        break;
                    }
                    context.SaveChanges();
                    Console.WriteLine("Library updated successfully.");
                    break;
                case "4":
                    Console.Write("Enter Library ID to delete: ");
                    var libraryIdToDelete = int.Parse(Console.ReadLine()!);
                    var libraryToDelete = context.Libraries.Find(libraryIdToDelete);
                    if (libraryToDelete == null)
                    {
                        Console.WriteLine("Library not found.");
                        break;
                    }
                    context.Libraries.Remove(libraryToDelete);
                    context.SaveChanges();
                    Console.WriteLine("Library deleted successfully.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        private static void BorrowedBooksMenu(LibraryContext context)
        {
            Console.WriteLine("\n--- Manage Borrowed Books ---");
            Console.WriteLine("1. Borrow Book");
            Console.WriteLine("2. Return Book");
            Console.WriteLine("3. View All Borrowed Books");
            Console.Write("Select an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var readerId = GetIdValid("Enter Reader ID: ");
                    var bookId = GetIdValid("Enter Book ID: ");
                    var borrowDate = GetDateValid("Enter Borrow Date (yyyy-mm-dd): ");
                    if (borrowDate == default)
                    {
                        break;
                    }

                    var bookExists = context.Books.Any(b => b.Id == bookId);
                    var readerExists = context.Readers.Any(r => r.Id == readerId);
                    if (!bookExists || !readerExists)
                    {
                        Console.WriteLine("Invalid Book or Reader ID.");
                        break;
                    }

                    // Получаем книгу и ее библиотеку
                    var book = context.Books.Include(b => b.Library).FirstOrDefault(b => b.Id == bookId);
                    if (book == null || book.Library == null)
                    {
                        Console.WriteLine("Book or associated Library not found.");
                        break;
                    }

                    context.BorrowedBooks.Add(new BorrowedBook
                    {
                        BookId = bookId,
                        ReaderId = readerId,
                        BorrowDate = borrowDate,
                    });
                    context.SaveChanges();
                    Console.WriteLine("Book borrowed successfully.");
                    break;

                case "2":
                    var rId = GetIdValid("Enter Reader ID: ");
                    var bId = GetIdValid("Enter Book ID: ");
                    var borrowedBook = context.BorrowedBooks
                        .FirstOrDefault(bb => bb.ReaderId == rId && bb.BookId == bId && bb.ReturnDate == null);

                    if (borrowedBook == null)
                    {
                        Console.WriteLine("Borrowed book not found.");
                        break;
                    }

                    var returnDate = GetDateValid("Enter Return Date (yyyy-mm-dd): ");
                    if (returnDate == default)
                    {
                        break;
                    }

                    // Обновляем дату возврата
                    borrowedBook.ReturnDate = returnDate;

                    context.SaveChanges();
                    Console.WriteLine("Book returned successfully.");
                    break;

                case "3":
                    var borrowedBooks = context.BorrowedBooks
                        .Include(bb => bb.Book)
                        .Include(bb => bb.Reader)
                        .ToList();
                    Console.WriteLine("--- Borrowed Books ---");
                    foreach (var bb in borrowedBooks)
                        Console.WriteLine($"Reader: {bb.Reader.Name}, Book: {bb.Book.Title}, Borrow Date: {bb.BorrowDate:yyyy-MM-dd}, Return Date: {(bb.ReturnDate.HasValue ? bb.ReturnDate.Value.ToString("yyyy-MM-dd") : "Not Returned")}");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        private static DateOnly GetDateValid(string promt)
        {
            DateOnly date;
            while (true)
            {
                Console.WriteLine(promt);
                string input = Console.ReadLine();
                if (!DateOnly.TryParse(input, out date))
                {
                    Console.WriteLine("Invalid date format. Please enter a valid number.");
                }
                else
                {
                    return date;
                }
            }
        }

        private static int GetIdValid(string promt)
        {
            int id;
            while (true) 
            {
                Console.WriteLine(promt);
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input) || !int.TryParse(input, out id)) 
                {
                    Console.WriteLine("Invalid ID format. Please enter a valid number.");
                }
                else
                {
                    return id;
                }
            }
        }
        

    }

}


