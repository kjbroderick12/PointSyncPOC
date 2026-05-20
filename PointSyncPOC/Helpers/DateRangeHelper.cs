namespace PointSyncPOC.Services
{
    public static class DateRangeHelper
    {
        public static (DateTime startUtc, DateTime endUtc) GetCurrentMonthUtc()
        {
            var nowUtc = DateTime.UtcNow;

            var startUtc = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var endUtc = startUtc.AddMonths(1);

            return (startUtc, endUtc);
        }
    }
}