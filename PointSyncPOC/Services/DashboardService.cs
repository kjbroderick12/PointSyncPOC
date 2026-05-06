using PointSyncPOC.Data;
using PointSyncPOC.DTOs;
using PointSyncPOC.ViewModels;
using Microsoft.EntityFrameworkCore;

public class DashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly AzureDevOpsService _azure;

    public DashboardService(
        ApplicationDbContext context,
        AzureDevOpsService azure)
    {
        _context = context;
        _azure = azure;
    }

    public async Task<List<WorkItemViewModel>> GetDashboardAsync(string userEmail)
    {
        var allItems = await GetManualItemsAsync(userEmail);

        return allItems
            .Where(x => x.DateCompleted.HasValue)
            .OrderByDescending(x => x.DateCompleted)
            .ToList();
    }

    // DB logic
    private async Task<List<WorkItemViewModel>> GetManualItemsAsync(string userEmail)
    {
        var user = await _context.Users
            .Include(u => u.WorkItems)
            .FirstOrDefaultAsync(u => u.Email == userEmail);

        return user?.WorkItems
            .Select(w => new WorkItemViewModel
            {
                ABNumber = w.ABNumber,
                Points = w.Points,
                DateCompleted = w.DateCompleted,
                IsManual = true
            })
            .ToList()
            ?? new List<WorkItemViewModel>();
    }


    // Mapping 
    private WorkItemViewModel MapAzureToViewModel(WorkItemDto x)
    {
        return new WorkItemViewModel
        {
            ABNumber = x.Id.ToString(),
            Points = x.StoryPoints ?? 0,
            DateCompleted = x.CompletedDate,
            IsManual = false
        };
    }
}