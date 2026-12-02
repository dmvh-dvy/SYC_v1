using SYC.Data.DTOs;
using SYC.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Utilities
{
    public static class ValidationHelper
    {
        public static IEnumerable<ValidationResult> Validate(this TimeEntry timeEntry)
        {
            // Task title cannot be empty
            if (timeEntry.WorkItem.Length < 0)
            {
                yield return new ValidationResult("Task title is required", new string[] { nameof(timeEntry.WorkItem) });
            }

            // Length of title Workitem is maximum 100 characters long
            if (timeEntry.WorkItem.Length > 100)
            {
                yield return new ValidationResult("Maximum length of Task title is 100 characters", new string[] { nameof(timeEntry.WorkItem) });
            }

            if (timeEntry.StartDate > timeEntry.EndDate)
            {
                yield return new ValidationResult("End date is after Start date", new string[] { nameof(timeEntry.WorkItem) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.StartDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.StartDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.EndDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.EndDate) });
            }

            yield return ValidationResult.Success!;
        }

        public static IEnumerable<ValidationResult> Validate(this TimeEntryManualDto timeEntry)
        {
            // Task title cannot be empty
            if (timeEntry.WorkItem!.IsWhiteSpace() || timeEntry.WorkItem! == string.Empty)
            {
                yield return new ValidationResult("Task title is required", new string[] { nameof(timeEntry.WorkItem) });
            }

            // Length of title Workitem is maximum 100 characters long
            if (timeEntry.WorkItem!.Length > 100)
            {
                yield return new ValidationResult("Maximum length of Task title is 100 characters", new string[] { nameof(timeEntry.WorkItem) });
            }

            if (timeEntry.StartDate > timeEntry.EndDate)
            {
                yield return new ValidationResult("End date is after Start date", new string[] { nameof(timeEntry.WorkItem) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.StartDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.StartDate.Hour < 6 || timeEntry.StartDate.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.StartDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.EndDate) });
            }

            // hh need to be between 6u00 and 22u
            if (timeEntry.EndDate!.Value.Hour < 6 || timeEntry.EndDate!.Value.Hour > 22)
            {
                yield return new ValidationResult("Hour needs to be between 6:00 and 22:00", new string[] { nameof(timeEntry.EndDate) });
            }

            yield return ValidationResult.Success!;
        }

    }
}
