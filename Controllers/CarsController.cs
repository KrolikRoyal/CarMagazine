using Magazin_41.Data.Context;
using Magazin_41.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace Magazin_41.Controllers
{
    public class CarsController : Controller
    {
        private CarDbContext db;
        IHostingEnvironment env;

        public CarsController(CarDbContext context, IHostingEnvironment hostingEnvironment)
        {
            db = context;
            env = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult AddCar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddCar(Car car, IFormFile uploadedFile)
        {
            if (uploadedFile != null)
            {
                //подучить  путьк папке slider
                string path = "/img/slider/" + Path.GetFileName(uploadedFile.FileName);
                car.Img = path;

                using (var fileStream = new FileStream(env.WebRootPath + path, FileMode.Create))
                {
                    uploadedFile.CopyTo(fileStream);
                }
            }
            db.Cars.Add(car);
            db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult EditCar(int CarId)
        {
            Car car = db.Cars.Find(CarId);
            return View(car);
        }

        [HttpPost]
        public IActionResult EditCar(Car car, IFormFile uploadedFile)
        {
            if (uploadedFile != null)
            {
                //подучить  путьк папке slider
                string path = "/img/slider/" + Path.GetFileName(uploadedFile.FileName);
                car.Img = path;

                using (var fileStream = new FileStream(env.WebRootPath + path, FileMode.Create))
                {
                    uploadedFile.CopyTo(fileStream);
                }
            }
            db.Entry(car).State = EntityState.Modified;
            db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}
