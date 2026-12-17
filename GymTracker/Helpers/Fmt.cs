using System.Globalization;

namespace GymTracker.Helpers
{
    /// <summary>Formatowanie liczb i dat po polsku w widokach.</summary>
    public static class Fmt
    {
        public static readonly CultureInfo Pl = new("pl-PL");

        public static string Num(double value) => value.ToString("0.#", Pl);

        public static string Int(double value) => Math.Round(value).ToString("N0", Pl);

        public static string Date(DateTime date) => date.ToString("d MMMM yyyy", Pl);

        public static string ShortDate(DateTime date) => date.ToString("dd.MM.yyyy", Pl);

        public static string DayMonth(DateTime date) => date.ToString("d MMM", Pl);
    }
}
