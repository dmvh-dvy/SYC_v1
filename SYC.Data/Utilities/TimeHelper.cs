
namespace SYC.Data.Utilities
{
    public static class TimeHelper
    {
        public static DateTime ToDateTime(DateOnly date, TimeOnly time)
        {
            return new DateTime(date, time, DateTimeKind.Utc);
        }
    }
}
