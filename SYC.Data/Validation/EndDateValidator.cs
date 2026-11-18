
using SYC.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Validation
{
    public sealed class EndDateValidator : ValidationAttribute
    {
        public string GetErrorMessage() => "End date needs to be later then Start Date";

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var timeEntry = validationContext.ObjectInstance as TimeEntry;

            if (timeEntry?.EndDate <= timeEntry?.StartDate)
            {
                return new ValidationResult(GetErrorMessage());
            }

            return ValidationResult.Success;
        }
    }
}
