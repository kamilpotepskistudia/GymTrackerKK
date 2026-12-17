namespace GymTracker.Models
{
    /// <summary>Jeden punkt na osi czasu wykresu (dzień lub tydzień).</summary>
    public class ChartPoint
    {
        /// <summary>Data w formacie yyyy-MM-dd.</summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>Podpis osi X, np. "12 lis".</summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>Wartość dla każdego ćwiczenia (klucz: squat, bench...).</summary>
        public Dictionary<string, double> Values { get; set; } = new();
    }

    public class ChartSeries
    {
        public string Key { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;
    }

    public class AnalyticsViewModel
    {
        public List<ChartSeries> Lifts { get; set; } = new();

        /// <summary>Najlepszy szacowany 1RM danego dnia.</summary>
        public List<ChartPoint> OneRm { get; set; } = new();

        /// <summary>Największy ciężar danego dnia.</summary>
        public List<ChartPoint> Weight { get; set; } = new();

        /// <summary>Suma objętości w kolejnych tygodniach (od poniedziałku).</summary>
        public List<ChartPoint> Volume { get; set; } = new();
    }
}
