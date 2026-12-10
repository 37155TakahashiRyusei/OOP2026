using Microsoft.AspNetCore.Mvc;
using Library.Models;

namespace Library.Controllers {
    public class LoginController : Controller {
        public IActionResult Index() {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password) {
            if (!string.IsNullOrWhiteSpace(username) &&
                password == "1234") {
                LibraryStorage.CurrentUser = username;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "ログイン失敗";
            return View("Index");
        }

        public IActionResult Logout() {
            LibraryStorage.CurrentUser = "";

            return RedirectToAction("Index");
        }
    }
}