using SYC.Data.Utilities;

namespace SYC.Data.DTOs
{
    // dto for manual time tracking
    // unique id is created in db
    //[TimeValidation]
    public class TimeEntryManualDto 
    {
        public string? WorkItem { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
        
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
        public DateTime StartDate { get; set; }
    }

    // dto for auto time tracking - update existing time entry
    public class TimeEntryAutoUpdateDto : TimeEntryAutoBaseDto
    {
        public DateTime? EndDate { get; set; }
    }
}