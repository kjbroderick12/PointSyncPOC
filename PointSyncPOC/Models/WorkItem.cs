using Microsoft.AspNetCore.SignalR;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PointSyncPOC.Models
{
    public class WorkItem
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [ForeignKey("UserId")]
        public int UserId { get; set; }
        
        [Required]
        public string ABNumber { get; set; }

        [Required]
        public int Points { get; set; }

        [Required]
        public DateTime DateCompleted { get; set; }
    }
}
