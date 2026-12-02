using SYC.Data.Utilities;
using System.ComponentModel.DataAnnotations;
using System.Timers;

namespace SYC.Data.Models
{
    /// <summary>
    /// A class that represents a time registration
    /// </summary>
    /// More info about DateTime:
    // https://learn.microsoft.com/en-us/dotnet/standard/datetime/choosing-between-datetime
    //[TimeValidation]
    public class TimeEntry : _baseModel //, IValidatableObject
    {
        public string WorkItem { get; set; } = string.Empty;


        public DateTime StartDate { get; set; }


        public DateTime? EndDate { get; set; }


        public TimeSpan? Duration { get; set; }

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    return ValidationHelper.Validate(this);
        //}
    }
}