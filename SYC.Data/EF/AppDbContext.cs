using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SYC.Data.Models;
using SYC.Data.Utilities;

namespace SYC.Data.EF
{
    // Factory is required for Code First Migration creation
    //public class ContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    //{
    //    public AppDbContext CreateDbContext(string[] args)
    //    {
    //        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
    //        return new AppDbContext(optionsBuilder.Options);
    //    }
    //}

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TimeEntry> TimeEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("uuid-ossp");
        }

        //protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        //{
        //    configurationBuilder
        //        .Properties<DateTimeOffset>()
        //        .HaveConversion<DateTimeOffsetConverter>();
        //}
    }
}