using Microsoft.AspNetCore.Mvc;
using TempManager.Models;
using System;
using System.Linq;

namespace TempManager.Controllers
{
    public class ValidationController : Controller
    {
        // Private property to hold database context
        private TempManagerContext data { get; set; }

        // Constructor - receives TempManagerContext via dependency injection
        public ValidationController(TempManagerContext ctx)
        {
            data = ctx;
        }

        // GET: Validation/CheckDate?date=2024-01-01
        [HttpGet]
        public JsonResult CheckDate(string date)
        {
            // Try to parse the incoming date string
            if (DateTime.TryParse(date, out DateTime parsedDate))
            {
                // Query database for a Temp record with the same date
                var existingTemp = data.Temps
                    .FirstOrDefault(t => t.Date.HasValue && t.Date.Value.Date == parsedDate.Date);

                // Return true if date is available (no existing record)
                if (existingTemp == null)
                {
                    return Json(true);  // Valid - date is unique
                }
                else
                {
                    // Invalid - date already exists
                    return Json($"Date {parsedDate:d} is already in the database. Please enter a different date.");
                }
            }

            // Invalid date format
            return Json("Invalid date format. Please enter a valid date (MM/DD/YYYY).");
        }
    }
}