using Magazin_41.Data.Context;
using Magazin_41.Data.Mocks;
using Microsoft.AspNetCore.Mvc;

namespace Magazin_41.Controllers
{

    public class HomeController : Controller
    {
        private CarDbContext db;
        public HomeController(CarDbContext context)
        {
            db = context;
        }
        public IActionResult Index()
        {
            ViewBag.Massage = "Главная страница сайта";
            MockCars mockCars = new MockCars();
            return View(db.Cars.ToList());
        }

        public RedirectToActionResult AddAllCars()
        {
            var mockCars = new MockCars();
            foreach (var car in mockCars.Cars)
            {
                db.Cars.Add(car);
            }
            db.SaveChanges();
            return new RedirectToActionResult("Index", "Home", null);
        }

        public IActionResult CarInfo(int carId)
        {
            ViewBag.Title = db.Cars.Find(carId).CarName;
            return View(db.Cars.Find(carId));
        }
    }
}
