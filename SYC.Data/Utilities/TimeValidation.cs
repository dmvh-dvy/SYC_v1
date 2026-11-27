using SYC.Data.DTOs;
using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Utilities
{
    public class TimeValidation : ValidationAttribute
    {
        // year can not be before .... ?

        // year cannot be in the future

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var timeEntry = (TimeEntryManualDto)value!;

            if (timeEntry == null)
            {
                return new ValidationResult("Time Entry cannot be empty");
            }

            return ValidationResult.Success;
        }






    }
}
