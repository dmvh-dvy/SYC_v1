
using SYC.Data.Models;
using SYC.Data.Repositories;
using SYC.Data.DTOs;
using SYC.Data.Utilities;

namespace SYC.Data.Services
{
    public class TimeService(ITimeRepo _repo) : ITimeService
    {

        // get all time registries for presentation overview
        public async Task<IReadOnlyList<TimeEntryDto>> GetTimeEntriesAsync()
        {
            var timeEntries = await _repo.GetAllAsync() as List<TimeEntry>;

            return await TimeMapper.MapTimeEntriesToDtoListAsync(timeEntries!);
        }

        // register a new and complete time entry (needs a start- AND enddate)
        public async Task RegisterTimeEntryAsync(TimeEntryDto dto)
        {
            // calculate duration based of difference between end- and start date
            dto.Duration = await CalculateDurationAsync(dto);

            // map Time entry DTO to time entry MODEL
            var timeEntry = await TimeMapper.MapDtoToTimeEntryAsync(dto);

            // add newly created time entry and save to db
            await _repo.CreateAsync(timeEntry);
            await _repo.SaveAsync();
        }


        private async Task<TimeSpan> CalculateDurationAsync(TimeEntryDto dto)
        {
            return dto.EndDate.Date - dto.StartDate.Date;
        }
    }
}