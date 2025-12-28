using Microsoft.AspNetCore.Mvc;
using RentCarApp.Data;
using RentCarApp.Models;
using Microsoft.EntityFrameworkCore;

namespace RentCarApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {

            var user = await _context.MsCustomer
                .FirstOrDefaultAsync(u => u.email == email && u.password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Customer_id);
                HttpContext.Session.SetString("UserName", user.name);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email atau Password salah!";
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(MsCustomer customer)
        {
            var lastCustomer = await _context.MsCustomer
                .OrderByDescending(c => c.Customer_id)
                .FirstOrDefaultAsync();
            
            int nextId = 1;
            if (lastCustomer != null && lastCustomer.Customer_id.Length > 3)
            {
                if (int.TryParse(lastCustomer.Customer_id.Substring(3), out int currentId))
                {
                    nextId = currentId + 1;
                }
            }
            customer.Customer_id = "CUS" + nextId.ToString("D3");

            ModelState.Remove("Customer_id");

            if (ModelState.IsValid)
            {
                _context.MsCustomer.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }


            return View(customer);
        }


        public IActionResult Logout()
        {

            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}