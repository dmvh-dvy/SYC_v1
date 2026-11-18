
using SYC.Data.Validation;
using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Models
{
    public class TimeEntry
    {
        /// <summary>
        /// A class that represents a time registration
        /// </summary>
        /// More info about DateTime:
        // https://learn.microsoft.com/en-us/dotnet/standard/datetime/choosing-between-datetime

        [Key]
        public Guid Id { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        [EndDateValidator]
        public DateTime EndDate { get; set; }
        /// <summary>
        /// Reflecting the time interval between start - and enddate
        /// </summary>
        public TimeSpan Duration { get; set; }
    }
}