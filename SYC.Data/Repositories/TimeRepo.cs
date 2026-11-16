using SYC.Data.Models;
using Microsoft.EntityFrameworkCore;
using SYC.Data.EF;

namespace SYC.Data.Repositories
{
    public class TimeRepo(AppDbContext _db) : ITimeRepo
    {
        // get all time entries
        public async Task<IReadOnlyList<TimeEntry>> GetAllAsync()
        {
            return await _db.TimeEntries.ToListAsync();
        }

        public async Task CreateAsync(TimeEntry entity)
        {
            await _db.TimeEntries.AddAsync(entity);
        }

        // save all changes
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}