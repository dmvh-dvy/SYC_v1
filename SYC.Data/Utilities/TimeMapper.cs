using SYC.Data.Models;
using SYC.Data.DTOs;

namespace SYC.Data.Utilities
{
    public static class TimeMapper
    {
        // mapping needed from backend to front end
        public static async Task<TimeEntryViewModel> ToDtoAsync(this TimeEntry entry)
        {
            return new TimeEntryViewModel
            {
                StartDate = entry.StartDate,
                EndDate = entry.EndDate,
                Duration = entry.Duration,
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
                StartDate = TimeHelper.ToDateTime(dto.StartDate, dto.StartTime),
                EndDate = TimeHelper.ToDateTime(dto.EndDate!.Value, dto.EndTime!.Value),
                Nfu = dto.Nfu
            };
        }

        // map new auto created time entry with only a startdate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoAddDto dto)
        {
            return new TimeEntry
            {
                StartDate = TimeHelper.ToDateTime(dto.StartDate, dto.StartTime),
                Nfu = dto.Nfu
            };
        }

        // map an updated auto time entry with startdate and enddate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoUpdateDto dto)
        {
            return new TimeEntry
            {
                EndDate = TimeHelper.ToDateTime(dto.EndDate!.Value, dto.EndTime!.Value),
                Nfu = dto.Nfu
            };
        }
    }
}