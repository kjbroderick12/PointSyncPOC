using System.ComponentModel.DataAnnotations;

namespace PointSyncPOC.ViewModels
{
    public class CreateWorkItemViewModel
    {
        [Required(ErrorMessage = "AB Number is required")]
        public string ABNumber { get; set; } = string.Empty;

        [Required]
        [Range(1, 40, ErrorMessage = "Points must be between 1 and 40")]
        public int Points { get; set; }

        [Required(ErrorMessage = "Completion date is required")]
        public DateTime? DateCompleted { get; set; }
    }
}
