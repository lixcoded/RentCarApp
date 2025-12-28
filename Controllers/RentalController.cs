using Microsoft.AspNetCore.Mvc;
using RentCarApp.Data;
using RentCarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace RentCarApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> Sewa(string id, DateTime pickup, DateTime @return)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Auth");

            var car = await _context.MsCar
                .Include(c => c.MsCarImages)
                .FirstOrDefaultAsync(m => m.Car_id == id);

            if (car == null) return NotFound();

            int totalDays = (@return - pickup).Days;
            if (totalDays <= 0) totalDays = 1;

            ViewBag.Pickup = pickup;
            ViewBag.Return = @return;
            ViewBag.TotalHarga = totalDays * (car.price_per_day ?? 0);
            ViewBag.CustomerName = userName;

            return View(car);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(string Car_id, DateTime rental_date, DateTime return_date, decimal total_price)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Auth");

            var lastRental = await _context.TrRental.OrderByDescending(r => r.Rental_id).FirstOrDefaultAsync();
            int nextId = (lastRental != null) ? int.Parse(lastRental.Rental_id.Substring(3)) + 1 : 1;

            var newRental = new TrRental
            {
                Rental_id = "REN" + nextId.ToString("D3"),
                Customer_id = userId,
                Car_id = Car_id,
                rental_date = rental_date,
                return_date = return_date,
                total_price = total_price,
                payment_status = true 
            };

            _context.TrRental.Add(newRental);
            await _context.SaveChangesAsync();

            return RedirectToAction("History");
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Auth");

            var history = await _context.TrRental
                .Include(r => r.Car) 
                .Where(r => r.Customer_id == userId)
                .OrderByDescending(r => r.rental_date)
                .ToListAsync();

            return View(history);
        }
    }
}