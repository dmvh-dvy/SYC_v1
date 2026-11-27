using System.ComponentModel.DataAnnotations;

namespace SYC.Data.DTOs
{
    // dto for manual time tracking
    // unique id is created in db
    public class TimeEntryManualDto 
    {
        [Required]
        [StringLength(100, ErrorMessage = "Task title can't be more than 100 characters.")]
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