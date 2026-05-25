using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointSyncPOC.ViewModels;
using PointSyncPOC.Data;
using PointSyncPOC.Models;
using Microsoft.AspNetCore.Http;

namespace PointSyncPOC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim().ToLower();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                user = new User
                {
                    Email = email
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index", "Dashboard");
        }
    }
}