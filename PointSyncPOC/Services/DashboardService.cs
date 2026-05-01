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
        var manualItems = await GetManualItemsAsync(userEmail);
        var azureItems = await GetAzureItemsAsync(userEmail);

        return manualItems
            .Concat(azureItems)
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

    // Azure logic
    private async Task<List<WorkItemViewModel>> GetAzureItemsAsync(string userEmail)
    {
        var allItems = await _azure.GetCompletedWorkItemsAsync(userEmail);

        return allItems
            .Where(x => !string.IsNullOrWhiteSpace(x.AssignedToEmail) &&
             x.AssignedToEmail.Trim().Equals(userEmail.Trim(), StringComparison.OrdinalIgnoreCase))
            .Select(MapAzureToViewModel)
            .ToList();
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