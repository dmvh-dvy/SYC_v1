using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Models
{
    /// <summary>
    /// A class that represents a time registration
    /// </summary>
    /// More info about DateTime:
    // https://learn.microsoft.com/en-us/dotnet/standard/datetime/choosing-between-datetime
    public class TimeEntry
    {
        [Key] public Guid Id { get; set; }
      
        public DateTime StartDate { get; set; }
        
        public DateTime? EndDate { get; set; }
        
        public TimeSpan? Duration { get; set; }
        
        public Guid? Nfu {  get; set; }
    }
}