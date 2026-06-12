namespace PointSyncPOC.ViewModels;

public class WorkItemListViewModel
{
    public List<WorkItemViewModel> Items { get; set; } = new();
    public string EmptyMessage { get; set; } = "No items found.";
    public string AccentColor { get; set; } = "#6366f1";
}
