using Microsoft.EntityFrameworkCore;
using PointSyncPOC.Data;
using PointSyncPOC.Models;
using PointSyncPOC.ViewModels;

namespace PointSyncPOC.Services
{
    public class WorkItemService
    {
        private readonly ApplicationDbContext _context;

        public WorkItemService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateManualWorkItemAsync(
            string email,
            CreateWorkItemViewModel model)
        {
            var user = await GetOrCreateUserAsync(email);

            var workItem = new WorkItem
            {
                ABNumber = model.ABNumber,
                Points = model.Points,
                DateCompleted = model.DateCompleted ?? DateTime.UtcNow,
                UserId = user.Id,
                IsManual = true
            };

            _context.WorkItems.Add(workItem);

            await _context.SaveChangesAsync();
        }

        private async Task<User> GetOrCreateUserAsync(string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user != null)
            {
                return user;
            }

            user = new User
            {
                Email = email
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<EditWorkItemViewModel?> GetManualWorkItemForEditAsync(int id)
        {
            var workItem = await _context.WorkItems
                .FirstOrDefaultAsync(w => w.Id == id && w.IsManual);

            if (workItem == null)
            {
                return null;
            }

            return new EditWorkItemViewModel
            {
                Id = workItem.Id,
                ABNumber = workItem.ABNumber,
                Points = workItem.Points,
                DateCompleted = workItem.DateCompleted
            };
        }

        public async Task UpdateManualWorkItemAsync(EditWorkItemViewModel model)
        {
            var workItem = await _context.WorkItems
                .FirstOrDefaultAsync(w => w.Id == model.Id && w.IsManual);

            if (workItem == null)
            {
                return;
            }

            workItem.ABNumber = model.ABNumber;
            workItem.Points = model.Points;
            workItem.DateCompleted = model.DateCompleted;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteManualWorkItemAsync(int id)
        {
            var workItem = await _context.WorkItems
                .FirstOrDefaultAsync(w => w.Id == id && w.IsManual);

            if (workItem == null)
                return;

            _context.WorkItems.Remove(workItem);
            await _context.SaveChangesAsync();
        }
    }
}