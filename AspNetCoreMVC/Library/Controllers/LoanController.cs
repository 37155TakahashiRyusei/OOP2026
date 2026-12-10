using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class LoanController : Controller {

        [HttpPost]
        public IActionResult Borrow(string title) {
            bool alreadyLoaned = LibraryStorage.Loans.Any(x =>x.Title == title && !x.IsReturned);

            if (alreadyLoaned) {
                TempData["Message"] =
                    $"{title} は現在貸出中です";

                return RedirectToAction("History");
            }

            LibraryStorage.Loans.Add(new LoanBook {
                Id = LibraryStorage.Loans.Count + 1,
                UserName = LibraryStorage.CurrentUser,
                Title = title,
                LoanDate = DateTime.Now,
                IsReturned = false
            });

            TempData["Message"] =
                $"{title} を貸し出しました";

            return RedirectToAction("History");
        }

        public IActionResult History() {
            return View(LibraryStorage.Loans);
        }

        public IActionResult Return(int id) {
            var book = LibraryStorage.Loans.FirstOrDefault(x => x.Id == id);

            if (book != null) {
                book.IsReturned = true;
            }

            TempData["Message"] = "返却しました";

            return RedirectToAction("History");
        }
    }
}