using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class LoginController : Controller {
        public IActionResult Index() {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password) {
            if (username == "admin" &&
                password == "1234") {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "ログイン失敗";
            return View("Index");
        }
    }
}