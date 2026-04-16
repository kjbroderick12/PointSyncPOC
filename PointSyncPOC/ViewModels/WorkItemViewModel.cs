using System.ComponentModel.DataAnnotations;

namespace PointSyncPOC.ViewModels
{
    public class WorkItemViewModel
    {
        [Required]
        public string ABNumber { get; set; } = string.Empty;

        [Required]
        public int Points { get; set; }

        [Required]
        public DateTime DateCompleted { get; set; }

        [Required]
        public bool IsManual { get; set; }
    }
}
