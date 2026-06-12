using System.ComponentModel.DataAnnotations;

namespace PointSyncPOC.ViewModels
{
    public class WorkItemViewModel
    {
        public int Id { get; set; }

        [Required]
        public string ABNumber { get; set; } = string.Empty;

        [Required]
        public int Points { get; set; }

        public DateTime? DateCompleted { get; set; }

        [Required]
        public bool IsManual { get; set; }

        public bool CanEdit { get; set; } = true;
    }
}
