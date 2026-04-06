using System.ComponentModel.DataAnnotations;

namespace PointSyncPOC.ViewModels
{
    public class UserViewModel
    {

        [EmailAddress]
        [Display(Name = "Email Address")]
        [Required]
        public string Email { get; set; } = string.Empty;
    }
}