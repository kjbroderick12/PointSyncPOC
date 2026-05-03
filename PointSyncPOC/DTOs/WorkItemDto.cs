namespace PointSyncPOC.DTOs
{
    public class WorkItemDto
    {
        public int Id { get; set; }
        public string? AssignedTo { get; set; }
        public string? AssignedToEmail { get; set; }
        public int? StoryPoints { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}
