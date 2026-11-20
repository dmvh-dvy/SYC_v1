namespace SYC.Data.Models
{
    public class WorkItem : _baseModel
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public IReadOnlyList<TimeEntry>? TimeEntries { get; set; }
    }
}
