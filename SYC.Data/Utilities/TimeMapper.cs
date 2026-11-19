using SYC.Data.Models;
using SYC.Data.DTOs;

namespace SYC.Data.Utilities
{
    public static class TimeMapper
    {
        // mapping needed from front end to back end

        // map new auto created time entry with only a startdate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoAddDto dto)
        {
            return new TimeEntry
            {
                Id = dto.Id,
                StartDate = TimeHelper.ToDateTime(dto.StartDate, dto.StartTime),
            };
        }

        // map an updated auto time entry with startdate and enddate

        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryAutoUpdateDto dto)
        {
            return new TimeEntry
            {
                Id = dto.Id,
                EndDate = TimeHelper.ToDateTime(dto.EndDate!.Value, dto.EndTime!.Value)
            };
        }

        // map an new manual time entry with startdate and enddate
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryManualDto dto)
        {
            return new TimeEntry
            {
                Id = dto.Id,
                StartDate = TimeHelper.ToDateTime(dto.StartDate, dto.StartTime),
                EndDate = TimeHelper.ToDateTime(dto.EndDate!.Value, dto.EndTime!.Value)
            };
        }

        // mapping needed from backend to front end
        public static async Task<TimeEntryGetDto> ToDtoAsync(this TimeEntry entry)
        {
            return new TimeEntryGetDto
            {
                Id = entry.Id,
                StartDate = entry.StartDate,
                EndDate = entry.EndDate,
                Duration = entry.Duration,
            };
        }

        public static async Task<IReadOnlyList<TimeEntryGetDto>> MapTimeEntriesToDtoListAsync(this IReadOnlyList<TimeEntry> timeEntries)
        {
            var dtoList = new List<TimeEntryGetDto>();

            for (int i = 0; i < timeEntries.Count; i++)
            {
                var dto = await timeEntries[i].ToDtoAsync();
                dtoList.Add(dto);
            }

            return dtoList;
        }
    }
}