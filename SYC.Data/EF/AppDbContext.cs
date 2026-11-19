using Microsoft.EntityFrameworkCore;
using SYC.Data.Models;

namespace SYC.Data.EF
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TimeEntry> TimeEntries { get; set; }


        /// <summary>
        /// Override this methode for further configuration of how models are created
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // this method adds extra SQL-functions while building postgress DB
            // more info on: https://www.postgresql.org/docs/current/uuid-ossp.html 
            modelBuilder.HasPostgresExtension("uuid-ossp");
        }
    }
}