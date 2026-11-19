namespace SYC.Data.DTOs
{
    public abstract class TimeEntryBaseDto
    {
        public Guid Id { get; set; } 
    }

    // basic dto for data from backend to frontend
    public class TimeEntryGetDto : TimeEntryBaseDto
    {
        public required DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public TimeSpan? Duration { get; set; }
    }

    // dto for data from frontend tot backend - add new - auto tracking
    public class TimeEntryAutoAddDto : TimeEntryBaseDto
    {
        public DateOnly StartDate { get; set; }
      
        public TimeOnly StartTime { get; set; }
    }

    // dto for data from frontend tot backend - update existing - auto tracking
    public class TimeEntryAutoUpdateDto : TimeEntryBaseDto
    {
        public DateOnly? EndDate { get; set; }
      
        public TimeOnly? EndTime { get; set; }
    }

    // dto for data from frontend tot backend - add new - manual tracking
    public class TimeEntryManualDto : TimeEntryBaseDto
    {
        public DateOnly StartDate { get; set; }
      
        public TimeOnly StartTime { get; set; }
        
        public DateOnly? EndDate { get; set; }
        
        public TimeOnly? EndTime { get; set; }
    }
}