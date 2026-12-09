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

        public IActionResult Index() {
            return View(LibraryStorage.Books);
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