using PointSyncPOC.ViewModels;

namespace PointSyncPOC.ViewModels
{
    public class DashboardViewModel
    {
        public List<WorkItemViewModel> WorkItems { get; set; } = new();

        public DateTime? LastSyncTimeUtc { get; set; }
    }
}