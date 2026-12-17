namespace GymTracker.Helpers
{
    public static class Dates
    {
        /// <summary>Poniedziałek tygodnia, w którym wypada podana data.</summary>
        public static DateTime WeekStart(DateTime date)
        {
            var d = date.Date;
            return d.AddDays(-(((int)d.DayOfWeek + 6) % 7));
        }
    }
}
