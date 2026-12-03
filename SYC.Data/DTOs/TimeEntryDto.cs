namespace SYC.Data.DTOs
{
    // dto for manual time tracking
    // unique id is created in db
    public sealed class TimeEntryDto 
    {
        public string? WorkItem { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
        
        public Guid Nfu { get; set; } = Guid.NewGuid();
    }
}