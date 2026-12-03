using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SYC.Data.Models;

namespace SYC.Data.EF
{
    public class AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration) : DbContext(options)
    {
        internal DbSet<TimeEntry> TimeEntries { get; set; }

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

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"), 
                builder =>
                {
                    builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                });

            //  configuration so when mapping to tables and columns from .NET classes and properties happens,
            //  table- and column names will be written in lower case and with underscores as separators.
            optionsBuilder.UseSnakeCaseNamingConvention();
        }
    }
}