using Microsoft.AspNetCore.Mvc;
using Library.Models;

namespace Library.Controllers {
    public class MyPageController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}