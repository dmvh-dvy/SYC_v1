using SYC.Data.Models;
using SYC.Data.DTOs;

namespace SYC.Data.Utilities
{
    public static class TimeMapper
    {
        public static async Task<TimeEntry> MapDtoToTimeEntryAsync(TimeEntryDto dto)
        {
            return new TimeEntry
            {
                Id = dto.Id,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Duration = dto.Duration,
            };
        }

        public static async Task<TimeEntryDto> MapTimeEntryToDtoAsync(TimeEntry entry)
        {
            return new TimeEntryDto
            {
                Id = entry.Id,
                StartDate = entry.StartDate,
                EndDate = entry.EndDate,
                Duration = entry.Duration,
            };
        }

        public static async Task<IReadOnlyList<TimeEntryDto>> MapTimeEntriesToDtoListAsync(IReadOnlyList<TimeEntry> timeEntries)
        {
            var dtoList = new List<TimeEntryDto>();

            for (int i = 0; i < timeEntries.Count; i++)
            {
                var dto = await MapTimeEntryToDtoAsync(timeEntries[i]);
                dtoList.Add(dto);
            }

            return dtoList;
        }
    }
}