using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.Models;
using PointSyncPOC.Services;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AzureSyncService _azureSyncService;

        public AccountController(ApplicationDbContext context, AzureSyncService syncService)
        {
            _context = context;
            _azureSyncService = syncService;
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

            if (user.LastSyncTimeUtc == null)
            {
                await _azureSyncService.SyncUserAsync(user.Email, null);
            }

            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}