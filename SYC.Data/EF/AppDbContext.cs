using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SYC.Data.Models;

namespace SYC.Data.EF
{
    // Factory is required for Code First Migration creation
    public class ContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            return new AppDbContext(optionsBuilder.Options);
        }
    }

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TimeEntry> TimeEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("uuid-ossp");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseLazyLoadingProxies();
                optionsBuilder.UseNpgsql(GetConnectionString(), builder =>
                {
                    builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                });
                optionsBuilder.UseSnakeCaseNamingConvention();
            }

            base.OnConfiguring(optionsBuilder);
        }

        //TO CHECK: why use interpolation in string and why static method ??
        private static string GetConnectionString() => $"User ID=DMVHDEV;Password=V8#GykKUmSg94=ep;Host=psql.dmvh.corp;Port=5432;Database=SYC_DB;Pooling=true;CommandTimeout=300;ApplicationName=SYC_APP";
    }
}