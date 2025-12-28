using Microsoft.AspNetCore.Mvc;
using RentCarApp.Data;
using Microsoft.EntityFrameworkCore;
using RentCarApp.Models;

namespace RentCarApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? filterYear, string sortPrice, DateTime? pickupDate, DateTime? returnDate, int page = 1)
        {

            ViewBag.SelectedYear = filterYear;
            ViewBag.SelectedSort = sortPrice;
            ViewBag.Pickup = pickupDate?.ToString("yyyy-MM-dd");
            ViewBag.Return = returnDate?.ToString("yyyy-MM-dd");

  
            if (!pickupDate.HasValue || !returnDate.HasValue)
            {
                ViewBag.Message = "Silakan pilih tanggal Pickup dan Return terlebih dahulu untuk mendapatkan daftar mobil yang tersedia.";
                return View(new List<MsCar>());
            }

    
            var query = _context.MsCar.Include(c => c.MsCarImages).AsQueryable();

  
            query = query.Where(c => !_context.TrRental.Any(r => 
                r.Car_id == c.Car_id && 
                ((pickupDate >= r.rental_date && pickupDate <= r.return_date) || 
                 (returnDate >= r.return_date&& returnDate <= r.return_date))));

     
            if (filterYear.HasValue)
            {
                query = query.Where(c => c.year == filterYear);
            }

  
            query = sortPrice switch
            {
                "low" => query.OrderBy(c => c.price_per_day),
                "high" => query.OrderByDescending(c => c.price_per_day),
                _ => query.OrderBy(c => c.name) 
            };

            int pageSize = 6; 
            var totalItems = await query.CountAsync();
            var pagedData = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPage = page;

            return View(pagedData);
        }
        public IActionResult Contact(){
            return View();
        }
    }
}