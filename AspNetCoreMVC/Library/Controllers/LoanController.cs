using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class LoanController : Controller {
        private static List<LoanBook> _loanBooks = new();

        [HttpPost]
        public IActionResult Borrow(string title) {
            bool alreadyLoaned = _loanBooks.Any(x =>x.Title == title && !x.IsReturned);

            if (alreadyLoaned) {
                TempData["Message"] =
                    $"{title} は現在貸出中です";

                return RedirectToAction("History");
            }

            _loanBooks.Add(new LoanBook {
                Id = _loanBooks.Count + 1,
                Title = title,
                LoanDate = DateTime.Now,
                IsReturned = false
            });

            TempData["Message"] =
                $"{title} を貸し出しました";

            return RedirectToAction("History");
        }

        public IActionResult History() {
            return View(_loanBooks);
        }

        public IActionResult Return(int id) {
            var book = _loanBooks.FirstOrDefault(x => x.Id == id);

            if (book != null) {
                book.IsReturned = true;
            }

            TempData["Message"] = "返却しました";

            return RedirectToAction("History");
        }
    }
}