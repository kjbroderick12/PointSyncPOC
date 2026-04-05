using System.ComponentModel.DataAnnotations;

namespace PointSyncPOC.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }
    }
}
