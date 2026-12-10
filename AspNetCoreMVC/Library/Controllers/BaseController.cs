using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class BaseController : Controller {
        protected bool IsLoggedIn() {
            return !string.IsNullOrEmpty(
                LibraryStorage.CurrentUser);
        }

        protected IActionResult RedirectToLogin() {
            return RedirectToAction("Index","Login");
        }
    }
}