using SYC.Data.Models;
using SYC.Data.DTOs;

namespace SYC.Data.Utilities
{
    public static class TimeMapper
    {
        public static async Task<TimeEntry> ToEntityAsync(this TimeEntryDto dto)
        {
            return new TimeEntry
            {
                Id = dto.Id,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Duration = dto.Duration,
            };
        }

        public static async Task<TimeEntryDto> ToDtoAsync(this TimeEntry entry)
        {
            return new TimeEntryDto
            {
                Id = entry.Id,
                StartDate = entry.StartDate,
                EndDate = entry.EndDate,
                Duration = entry.Duration,
            };
        }

        public static async Task<IReadOnlyList<TimeEntryDto>> MapTimeEntriesToDtoListAsync(this IReadOnlyList<TimeEntry> timeEntries)
        {
            var dtoList = new List<TimeEntryDto>();

            for (int i = 0; i < timeEntries.Count; i++)
            {
                var dto = await timeEntries[i].ToDtoAsync();
                dtoList.Add(dto);
            }

            return dtoList;
        }
    }
}