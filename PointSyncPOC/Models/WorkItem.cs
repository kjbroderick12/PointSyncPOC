using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PointSyncPOC.Models
{
    public class WorkItem
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        public User User { get; set; } = null!; 

        [Required]
        public string ABNumber { get; set; } = string.Empty;

        [Required]
        public int Points { get; set; }

        [Required]
        public DateTime? DateCompleted { get; set; }

        public bool IsManual { get; set; } = false;

        public string SourceTeam { get; set; } = string.Empty;
    }
}