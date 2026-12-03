using SYC.Data.Models;
using Microsoft.EntityFrameworkCore;
using SYC.Data.EF;

namespace SYC.Data.Repositories
{
    public sealed class TimeRepo(AppDbContext _db) : ITimeRepo
    {
        // get all time entries
        public async Task<IReadOnlyList<TimeEntry>> GetAllAsync()
        {
            return await _db.TimeEntries.ToListAsync();
        }

        // get time entry by unique id
        public async Task<TimeEntry> GetAsync(Guid id)
        {
            return await _db.TimeEntries.SingleAsync(x => x.Id == id);
        }

        // add new time entry
        public async Task CreateAsync(TimeEntry entity)
        {
            await _db.TimeEntries.AddAsync(entity);
        }

        // update existing time entry
        public async Task UpdateAsync(TimeEntry entity)
        {
            await _db.TimeEntries.Where(x => x.Id == entity.Id)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.EndDate, entity.EndDate)
                .SetProperty(p => p.Duration, entity.Duration));
        }

        // save all changes
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}