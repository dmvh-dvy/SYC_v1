namespace SYC.Data.DTOs
{
    // dto for manual time tracking
    // unique id is created in db
    public class TimeEntryManualDto
    {
        public DateOnly StartDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public DateOnly? EndDate { get; set; }

        public TimeOnly? EndTime { get; set; }
        
        public Guid Nfu { get; set; } = Guid.NewGuid();
    }

    // base dto model for auto time tracking
    // unique id is created in presentation layer 
    public abstract class TimeEntryAutoBaseDto
    {
        public Guid Nfu { get; set; } = Guid.NewGuid();
    }

    // dto for auto time tracking - create new time entry
    public class TimeEntryAutoAddDto : TimeEntryAutoBaseDto
    {
        public DateOnly StartDate { get; set; }
      
        public TimeOnly StartTime { get; set; }
    }

    // dto for auto time tracking - update existing time entry
    public class TimeEntryAutoUpdateDto : TimeEntryAutoBaseDto
    {
        public DateOnly? EndDate { get; set; }
      
        public TimeOnly? EndTime { get; set; }
    }
}