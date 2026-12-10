using Library.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Library.Controllers {
    public class HomeController : Controller {
        public IActionResult Index() {
            if (string.IsNullOrEmpty(
                LibraryStorage.CurrentUser)) {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var rankings = LibraryStorage.Loans.GroupBy(x => x.Title).Select(g => new Ranking{
                Title = g.Key, LoanCount = g.Count()
            }).OrderByDescending(x => x.LoanCount).Take(3).ToList();

            for (int i = 0; i < rankings.Count; i++) {
                rankings[i].Rank = i + 1;
            }

            return View(rankings);
        }

        public IActionResult Privacy() {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
