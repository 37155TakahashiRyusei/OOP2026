using Library.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers {
    public class ReservationController : Controller {

        [HttpPost]
        public IActionResult Create(string title) {
            LibraryStorage.Reservations.Add(new Reservation {
                Id = LibraryStorage.Reservations.Count + 1,
                UserName = LibraryStorage.CurrentUser,
                Title = title,
                ReservedAt = DateTime.Now
            });

            TempData["Message"] =
                $"{title} を予約しました";

            return RedirectToAction("Index");
        }

        public IActionResult Index() {
            return View(LibraryStorage.Reservations);
        }

        public IActionResult Cancel(int id) {
            var reservation = LibraryStorage.Reservations
                .FirstOrDefault(x => x.Id == id);

            if (reservation != null) {
                LibraryStorage.Reservations.Remove(reservation);
            }

            TempData["Message"] = "予約をキャンセルしました";

            return RedirectToAction("Index");
        }
    }
}