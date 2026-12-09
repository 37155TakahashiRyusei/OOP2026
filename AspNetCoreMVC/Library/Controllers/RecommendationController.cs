using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class RecommendationController : Controller {
        public IActionResult Index() {
            var borrowedTitles = LibraryStorage.Loans.Select(x => x.Title) .Distinct().ToList();

            var recommendations = LibraryStorage.Books.Where(book =>
                LibraryStorage.Recommendations.Any(r =>borrowedTitles.Contains(r.SourceTitle) && r.RecommendedTitle == book.Title))
                .Where(book => !borrowedTitles.Contains(book.Title)).ToList();

            return View(recommendations);
        }
    }
}