using Microsoft.AspNetCore.Mvc.Rendering;

namespace PointSyncPOC.ViewModels
{
    public class DashboardViewModel
    {
        public List<WorkItemViewModel> WorkItems { get; set; } = new();

        public DateTime? LastSyncTimeUtc { get; set; }

        public int SelectedMonth { get; set; }

        public int SelectedYear { get; set; }

        public List<SelectListItem> AvailableMonths { get; set; } = new();
    }
}