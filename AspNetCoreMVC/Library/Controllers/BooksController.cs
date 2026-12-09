using Library.Models;
using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class BooksController : Controller {
        private readonly GoogleBooksService _googleBooksService;

        public BooksController(
            GoogleBooksService googleBooksService) {
            _googleBooksService = googleBooksService;
        }

        public IActionResult Index(string keyword) {
            var books = LibraryStorage.Books;

            if (!string.IsNullOrWhiteSpace(keyword)) {
                books = books
                    .Where(x =>
                        x.Title.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(books);
        }

        public IActionResult Details(int id) {
            var book = LibraryStorage.Books.FirstOrDefault(b => b.Id == id);

            if (book == null) {
                return NotFound();
            }

            book.IsLoaned = LibraryStorage.Loans.Any(x => x.Title == book.Title &&!x.IsReturned);

            ViewBag.IsReserved =LibraryStorage.Reservations.Any(x => x.Title == book.Title);

            return View(book);
        }

        public async Task<IActionResult> Search(string keyword) {
            var books = await _googleBooksService.SearchBooksAsync(keyword);

            return View(books);
        }
    }
}