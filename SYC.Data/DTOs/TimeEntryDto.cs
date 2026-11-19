namespace SYC.Data.DTOs
{
    public class TimeEntryDto
    {
        public Guid Id { get; set; } 
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public TimeSpan? Duration { get; set; }
    }
}