namespace SYC.Data.DTOs
{
    public class TimeEntryDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public TimeSpan Duration { get; set; }
    }
}