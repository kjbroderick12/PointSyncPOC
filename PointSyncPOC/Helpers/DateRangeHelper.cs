namespace PointSyncPOC.Services
{
    public static class DateRangeHelper
    {
        private static readonly TimeZoneInfo PacificTime =
            TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");

        public static (DateTime startUtc, DateTime endUtc) GetReportingMonthUtc(int year, int month)
        {
            var startPacific = new DateTime(year, month, 1, 3, 0, 0, DateTimeKind.Unspecified);
            var endPacific = startPacific.AddMonths(1);

            return (
                TimeZoneInfo.ConvertTimeToUtc(startPacific, PacificTime),
                TimeZoneInfo.ConvertTimeToUtc(endPacific, PacificTime)
            );
        }

        public static (DateTime startUtc, DateTime endUtc) GetCurrentMonthUtc()
        {
            var nowUtc = DateTime.UtcNow;

            var nowPacific =
                TimeZoneInfo.ConvertTimeFromUtc(nowUtc, PacificTime);

            return GetReportingMonthUtc(nowPacific.Year, nowPacific.Month);
        }
    }
}