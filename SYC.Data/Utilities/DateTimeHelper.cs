namespace SYC.Data.Utilities
{
    public static class DateTimeHelper
    {
        public static DateTimeOffset ToDateTime(this DateTimeOffset dateTime)
        {
            return dateTime.ToUniversalTime();
        }
    }
}
