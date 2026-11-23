using SYC.Data.DTOs;
using System.Globalization;

namespace SYC.Data.Utilities
{
    public static class TimeHelper
    {
        public static TimeSpan CalculateDuration(this TimeEntryManualDto timeEntry)
        {
            var timeInterval = timeEntry.EndDate - timeEntry.StartDate;
            var days = timeInterval!.Value.Days;
            var hours = timeInterval!.Value.Hours;
            var minutes = timeInterval!.Value.Minutes;
            return new TimeSpan(days, hours, minutes, 0);
        }

        public static string Format(this DateTime date)
        {
            return date.ToString("ddd d MM yyyy HH:mm", CultureInfo.CreateSpecificCulture("nl-BE"));
        }

        public static string Format(this TimeSpan duration)
        {
            var days = duration.Days > 0 ? duration.Days.ToString().FormatDay() : string.Empty;
            var hours = duration.Hours > 0 ?  duration.Hours.ToString().FormatHours() : string.Empty;
            var minutes = duration.Minutes > 0 ? duration.Minutes.ToString().FormatMinutes() : string.Empty;
            var formattedDuration = $"{days} {hours} {minutes}";
            return formattedDuration;
        }

        private static string FormatDay(this string day) => $"{day} Days";

        private static string FormatHours(this string hours) => $"{hours} Hours";

        private static string FormatMinutes(this string minutes) => $"{minutes} Minutes";
    }
}
