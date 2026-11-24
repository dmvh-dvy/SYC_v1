using SYC.Data.Models;
using SYC.Data.ViewModels;

namespace SYC.Tests
{
    public static class MockData
    {
        #region TimeEntryViewModels
        public static TimeEntryViewModel TimeVM_1 = new TimeEntryViewModel()
        {
            StartDate = "1/1/2001",
            EndDate = "2/1/2001",
            Duration = "1 Day",
            Nfu = Guid.Parse("Nfu_VM_1"),
        };

        public static TimeEntryViewModel TimeVM_2 = new TimeEntryViewModel()
        {
            StartDate = "1/1/2001",
            EndDate = "1/2/2001",
            Duration = "1 Month",
            Nfu = Guid.Parse("Nfu_VM_2"),
        };

        public static TimeEntryViewModel TimeVM_3 = new TimeEntryViewModel()
        {
            StartDate = "1/1/2001",
            EndDate = "1/1/2002",
            Duration = "1 Year",
            Nfu = Guid.Parse("Nfu_VM_3"),
        };
        #endregion

        #region TimeEntries

        public static IReadOnlyList<TimeEntry> CreateTimeEntries()
        {
            var entry1 = new TimeEntry()
            {
                Id = Guid.Empty,
                Nfu = Guid.Empty,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(1),
                Duration = new TimeSpan(1, 0, 0),
            };

            var entry2 = new TimeEntry()
            {
                Id = Guid.Empty,
                Nfu = Guid.Empty,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(2),
                Duration = new TimeSpan(2, 0, 0),
            };

            var entry3 = new TimeEntry()
            {
                Id = Guid.Empty,
                Nfu = Guid.Empty,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(3),
                Duration = new TimeSpan(3, 0, 0),
            };

            return new List<TimeEntry> { entry1, entry2, entry3 };
        }

        public static TimeEntry TimeEntry_1 = new TimeEntry()
        {
           Id = Guid.Empty,
           Nfu = Guid.Empty,
           StartDate = DateTime.Now,
           EndDate= DateTime.Now.AddHours(1),
           Duration = new TimeSpan(1, 0, 0),
        };

        public static TimeEntry TimeEntry_2 = new TimeEntry()
        {
            Id = Guid.Empty,
            Nfu = Guid.Empty,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddHours(2),
            Duration = new TimeSpan(2, 0, 0),
        };

        public static TimeEntry TimeEntry_3 = new TimeEntry()
        {
            Id = Guid.Empty,
            Nfu = Guid.Empty,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddHours(3),
            Duration = new TimeSpan(3, 0, 0),
        };

        private static TimeEntryViewModel CreateNewTimeEntryVm()
        {
            var startDate = CreateNewDate(DateTime.UtcNow, 0, 0, 0, 0, 0);
            var endDate = CreateNewDate(DateTime.UtcNow, 0, 0, 0, 0, 0);

            return new TimeEntryViewModel()
            {
                StartDate = startDate.ToString(),
                EndDate = "1/1/2002",
                Duration = "1 Year",
                Nfu = Guid.Parse("Nfu_Test"),
            };
        }

        private static DateTime CreateNewDate(DateTime date, int addedYears, int addedMonths, int addedDays, int addedHours, int addedMinutes)
        {
            var year = date.Year + addedYears;
            var month = date.Month + addedMonths;
            var day = date.Day + addedDays;
            var hour = date.Hour + addedHours;
            var minute = date.Minute + addedMinutes;
            return new DateTime(year, month, day, hour, minute, 0);
        }
        #endregion

    }
}
