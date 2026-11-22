using SYC.Data.DTOs;
using SYC.Data.Models;
using System.Globalization;

namespace SYC.Data.Utilities
{
    public static class TimeMapper
    {
        // mapping needed from backend to front end
        public static async Task<TimeEntryViewModel> ToDtoAsync(this TimeEntry entry)
        {
            // format date time to specific presentation format
            return new TimeEntryViewModel
            {
                StartDate = entry.StartDate.ToString("ddd d MM yyyy HH:mm", CultureInfo.CreateSpecificCulture("nl-BE")),
                EndDate = entry.EndDate!.Value.ToString("ddd d MM yyyy HH:mm", CultureInfo.CreateSpecificCulture("nl-BE")),
                Duration = entry.Duration!.Value.ToString(@"hh\:mm", CultureInfo.CreateSpecificCulture("nl-BE")),
                Nfu = entry.Nfu!.Value
            };
        }

        public static async Task<IReadOnlyList<TimeEntryViewModel>> MapTimeEntriesToDtoListAsync(this IReadOnlyList<TimeEntry> timeEntries)
        {
            var dtoList = new List<TimeEntryViewModel>();

            for (int i = 0; i < timeEntries.Count; i++)
            {
                var dto = await timeEntries[i].ToDtoAsync();
                dtoList.Add(dto);
            }

            return dtoList;
        }

        // map a new manual time entry with startdate and enddate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryManualDto dto)
        {
            return new TimeEntry
            {
                StartDate = dto.StartDate.ToUniversalTime(),
                EndDate = dto.EndDate!.Value.ToUniversalTime(),
                Nfu = dto.Nfu
            };
        }

        // map new auto created time entry with only a startdate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoAddDto dto)
        {
            return new TimeEntry
            {
                StartDate = dto.StartDate.ToUniversalTime(),
                Nfu = dto.Nfu
            };
        }

        // map an updated auto time entry with startdate and enddate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoUpdateDto dto)
        {
            return new TimeEntry
            {
                EndDate = dto.EndDate!.Value.ToUniversalTime(),
                Nfu = dto.Nfu
            };
        }
    }
}