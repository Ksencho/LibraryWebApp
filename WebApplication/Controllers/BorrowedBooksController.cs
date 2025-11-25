using ClassLibrary;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

public class BorrowedBooksController : Controller
{
    private readonly LibraryContext _context;

    //public BorrowedBooksController()
    //{
    //    _context = new LibraryContext(); 
    //}

    public BorrowedBooksController(LibraryContext context)
    {
        _context = context;
    }

    // GET: BorrowedBooks
    // Получение и отображение всех взятых книг с данными о книгах и читателях
    public async Task<IActionResult> Index()
    {
        var libraryContext = _context.BorrowedBooks
            .Include(b => b.Book)
            .Include(b => b.Reader);

        return View(await libraryContext.ToListAsync());
    }

    // GET: BorrowedBooks/Details/5
    public async Task<IActionResult> Details(int? bookId, int? readerId, string borrowDate)
    {
        if (bookId == null || readerId == null || string.IsNullOrEmpty(borrowDate))
        {
            return NotFound();
        }

        DateOnly parsedBorrowDate;
        if (!DateOnly.TryParse(borrowDate, out parsedBorrowDate))
        {
            return NotFound(); 
        }

        // получаем запись о книге из бд
        var borrowedBook = await _context.BorrowedBooks
            .Include(bb => bb.Book)
            .Include(bb => bb.Reader)
            .Include(bb => bb.Book.Library)
            .FirstOrDefaultAsync(bb => bb.BookId == bookId && bb.ReaderId == readerId && bb.BorrowDate == parsedBorrowDate);

        if (borrowedBook == null)
        {
            return NotFound(); 
        }

        return View(borrowedBook); 
    }

    // GET: BorrowedBooks/Create
    // Отображение формы для создания новой записи о взятой книге
    public IActionResult Create()
    {
        // Создаем список книг с их названиями и авторами и библиотеками
        var bbl = new List<BookWithLibrary>();

        // Получаем все книги с информацией о библиотеке
        var list = _context.Books.Include("Library").ToList();

        // Формируем список книг с полным названием, автором и библиотекой
        foreach (var book in list)
        {
            var bl = new BookWithLibrary
            {
                BookId = book.Id,
                FullName = book.Title + " " + book.Author + " " + book.Library.Name
            };
            bbl.Add(bl);
        }

        ViewBag.Books = new SelectList(bbl, "BookId", "FullName");
        ViewData["ReaderId"] = new SelectList(_context.Readers, "Id", "Name"); 
        return View();
    }

    // POST: BorrowedBooks/Create
    // Обработка отправки формы для создания новой записи о взятой книге
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BookId,ReaderId,BorrowDate,ReturnDate,LibraryId")] BorrowedBook borrowedBook)
    {
        ModelState.Remove(nameof(Book)); 
        ModelState.Remove(nameof(Reader)); 

        if (ModelState.IsValid)
        {
            _context.Add(borrowedBook); 
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)); 
        }

        ViewBag.Books = new SelectList(_context.Books, "Id", "Title", borrowedBook.BookId);
        ViewData["ReaderId"] = new SelectList(_context.Readers, "Id", "Name", borrowedBook.ReaderId);
        return View(borrowedBook);
    }

    // GET: BorrowedBooks/Edit/5
    //Отображение формы редактирования
    public async Task<IActionResult> Edit(int? bookId, int? readerId, string borrowDate)
    {
        if (bookId == null || readerId == null || string.IsNullOrEmpty(borrowDate))
        {
            return NotFound();
        }

        DateOnly parsedBorrowDate;
        if (!DateOnly.TryParse(borrowDate, out parsedBorrowDate))
        {
            return NotFound();
        }

        var borrowedBook = await _context.BorrowedBooks
            .Include(bb => bb.Book)
            .Include(bb => bb.Reader)
            .FirstOrDefaultAsync(bb => bb.BookId == bookId && bb.ReaderId == readerId && bb.BorrowDate == parsedBorrowDate);

        if (borrowedBook == null)
        {
            return NotFound();
        }

        // Формируем список книг с подробной информацией о библиотеках
        var bbl = new List<BookWithLibrary>();
		// Получаем все книги с информацией о библиотеке
		var list = _context.Books.Include(b => b.Library).ToList();
        foreach (var book in list)
        {
            var bl = new BookWithLibrary
            {
                BookId = book.Id,
                FullName = book.Title + " " + book.Author + " " + book.Library.Name
            };
            bbl.Add(bl);
        }

        ViewData["BookId"] = new SelectList(bbl, "BookId", "FullName", borrowedBook.ReaderId);
        ViewData["ReaderId"] = new SelectList(_context.Readers, "Id", "Name", borrowedBook.ReaderId);
        return View(borrowedBook);
    }

    // POST: BorrowedBooks/Edit/5
    // Обработка отправки формы для обновления записи о взятой книге
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int bookId, int readerId, string borrowDate, [Bind("BookId,ReaderId,BorrowDate,ReturnDate")] BorrowedBook borrowedBook)
    {
        if (bookId != borrowedBook.BookId || readerId != borrowedBook.ReaderId || !DateOnly.TryParse(borrowDate, out DateOnly parsedBorrowDate))
        {
            return NotFound(); 
        }

        // Получаем запись о взятой книге из базы данных
        var borrowedBookFromDb = await _context.BorrowedBooks
            .Include(bb => bb.Book)
            .Include(bb => bb.Reader)
            .FirstOrDefaultAsync(bb => bb.BookId == bookId && bb.ReaderId == readerId && bb.BorrowDate == parsedBorrowDate);

        if (borrowedBookFromDb == null)
        {
            return NotFound();
        }

        // Отсоединяем текущую запись и обновляем дату возврата
        _context.Entry(borrowedBookFromDb).State = EntityState.Detached;
        borrowedBookFromDb.ReturnDate = borrowedBook.ReturnDate;
        _context.BorrowedBooks.Update(borrowedBookFromDb); 

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BorrowedBookExists(borrowedBook.BookId, borrowedBook.ReaderId, borrowedBook.BorrowDate))
            {
                return NotFound(); 
            }
            else
            {
                throw; 
            }
        }

        return RedirectToAction(nameof(Index)); 
    }

    // GET: BorrowedBooks/Delete/5
    // Отображение страницы подтверждения удаления записи о взятой книге
    public async Task<IActionResult> Delete(int? bookId, int? readerId, string borrowDate)
    {
        if (bookId == null || readerId == null || string.IsNullOrEmpty(borrowDate))
        {
            return NotFound();
        }

        DateOnly parsedBorrowDate;
        if (!DateOnly.TryParse(borrowDate, out parsedBorrowDate))
        {
            return NotFound();
        }

        var borrowedBook = await _context.BorrowedBooks
            .Include(bb => bb.Book)
            .Include(bb => bb.Reader)
            .FirstOrDefaultAsync(bb => bb.BookId == bookId && bb.ReaderId == readerId && bb.BorrowDate == parsedBorrowDate);

        if (borrowedBook == null)
        {
            return NotFound();
        }

        return View(borrowedBook); // Отображаем подтверждение удаления записи
    }

    // POST: BorrowedBooks/Delete/5
    // Обработка подтверждения удаления записи о взятой книге
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int bookId, int readerId, string borrowDate)
    {
        DateOnly parsedBorrowDate;
        if (!DateOnly.TryParse(borrowDate, out parsedBorrowDate))
        {
            return NotFound();
        }

        var borrowedBook = await _context.BorrowedBooks
            .FirstOrDefaultAsync(bb => bb.BookId == bookId && bb.ReaderId == readerId && bb.BorrowDate == parsedBorrowDate);

        if (borrowedBook != null)
        {
            _context.BorrowedBooks.Remove(borrowedBook);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index)); 
    }

    // Вспомогательный метод для проверки существования записи о взятой книге
    private bool BorrowedBookExists(int bookId, int readerId, DateOnly borrowDate)
    {
        return _context.BorrowedBooks.Any(e => e.BookId == bookId && e.ReaderId == readerId && e.BorrowDate == borrowDate);
    }

}
