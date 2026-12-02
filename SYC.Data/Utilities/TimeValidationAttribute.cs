using SYC.Data.DTOs;
using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Utilities
{
    public class TimeValidationAttribute : ValidationAttribute
    {
        private string[]? _displayName;

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var timeEntry = value as TimeEntryManualDto;
            _displayName = new string[] { validationContext.MemberName! };


            // Task title cannot be empty
            if (timeEntry!.WorkItem.IsWhiteSpace() || timeEntry.WorkItem! == string.Empty)
            {
                return new ValidationResult("Task title is required", _displayName );
            }

            // Length of title Workitem is maximum 100 characters long
            if (timeEntry.WorkItem!.Length > 100)
            {
                return new ValidationResult("Maximum length of Task title is 100 characters", _displayName);
            }

            if (timeEntry.StartDate > timeEntry.EndDate)
            {
                return new ValidationResult("End date is after Start date", _displayName);
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                return new ValidationResult("Hour needs to be between 6:00 and 22:00", _displayName);
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                return new ValidationResult("Hour needs to be between 6:00 and 22:00", _displayName);
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                return new ValidationResult("Hour needs to be between 6:00 and 22:00", _displayName);
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                return new ValidationResult("Hour needs to be between 6:00 and 22:00", _displayName);
            }

            return ValidationResult.Success!;

        }
    }
}
