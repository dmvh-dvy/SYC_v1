using SYC.Data.DTOs;
using SYC.Data.Models;
using SYC.Data.Repositories;
using SYC.Data.Utilities;
using System.Globalization;

namespace SYC.Data.Services
{
    public class TimeService(ITimeRepo _repo) : ITimeService
    {
        // get all time registries for presentation overview
        public async Task<IReadOnlyList<TimeEntryViewModel>> GetTimeEntriesAsync()
        {
            var timeEntries = await _repo.GetAllAsync();

            return await timeEntries.MapTimeEntriesToDtoListAsync();
        }

        // get existing time entry by unique id
        public async Task<TimeEntryViewModel> GetTimeEntryAsync(Guid id)
        {
            var timeEntry = await _repo.GetAsync(id);

            return await timeEntry.ToDtoAsync();
        }

        // register a new time entry (with only start date)
        public async Task AddTimeEntryAsync(TimeEntryAutoAddDto dto)
        {
            // map dto to model
            var timeEntry = await TimeMapper.ToEntityAsync(dto);

            // add newly created time entry and save to db
            await _repo.CreateAsync(timeEntry);
            await _repo.SaveAsync();
        }

        public async Task AddTimeEntryAsync(TimeEntryManualDto dto)
        {
            // map dto to model
            var timeEntry = await TimeMapper.ToEntityAsync(dto);
            timeEntry.Duration = await CalculateDurationAsync(timeEntry);

            // add newly created time entry and save to db
            await _repo.CreateAsync(timeEntry);
            await _repo.SaveAsync();
        }

        // update existing time entry (with enddate and duration)
        public async Task UpdateTimeEntryAsync(TimeEntryAutoUpdateDto dto)
        {
            // map dto to model
            var timeEntry = await TimeMapper.ToEntityAsync(dto);

            // calculate duration based of difference between end- and start date
            timeEntry.Duration = await CalculateDurationAsync(timeEntry);

            // update and save to db
            await _repo.UpdateAsync(timeEntry);
            await _repo.SaveAsync();
        }

        private async Task<TimeSpan> CalculateDurationAsync(TimeEntry dto)
        {
            var duration = dto.EndDate!.Value - dto.StartDate;
            return new TimeSpan(duration.Days, duration.Hours, duration.Minutes);
        }
    }
}