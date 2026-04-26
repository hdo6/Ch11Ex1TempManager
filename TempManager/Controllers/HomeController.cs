using Microsoft.AspNetCore.Mvc;
using TempManager.Models;
using System.Linq;  // Add this for LINQ queries

namespace TempManager.Controllers
{
    public class HomeController : Controller
    {
        private TempManagerContext data { get; set; }
        public HomeController(TempManagerContext ctx) => data = ctx;

        public ViewResult Index()
        {
            var temps = data.Temps.OrderBy(t => t.Date).ToList();
            return View(temps);
        }

        [HttpGet]
        public ViewResult Add() => View(new Temp());

        [HttpPost]
        public IActionResult Add(Temp temp)
        {
            // Check for duplicate date (server-side validation)
            if (temp.Date.HasValue)
            {
                bool isDuplicate = data.Temps.Any(t => t.Date == temp.Date);
                if (isDuplicate)
                {
                    // Add property-level validation message for the Date field
                    ModelState.AddModelError("Date", $"Date {temp.Date.Value:d} is already in the database. Please enter a different date.");
                }
            }

            if (ModelState.IsValid)
            {
                data.Temps.Add(temp);
                data.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                // Requirement 11: Add model-level error
                ModelState.AddModelError("", "Please correct all errors");
                return View(temp);
            }
        }

        [HttpGet]
        public ViewResult Delete(int id)
        {
            var temp = data.Temps.Find(id);
            return View(temp);
        }

        [HttpPost]
        public RedirectToActionResult Delete(Temp temp)
        {
            data.Remove(temp);
            data.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}