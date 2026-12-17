namespace GymTracker.Models
{
    /// <summary>Podsumowanie jednego boju na pulpicie.</summary>
    public class LiftSummary
    {
        public Exercise Exercise { get; set; }

        /// <summary>Najlepszy szacowany 1RM.</summary>
        public double Best1RM { get; set; }

        /// <summary>Najcięższa seria (kg).</summary>
        public double Heaviest { get; set; }

        /// <summary>Szacowany 1RM kolejnych serii (od najstarszej) - do mini-wykresu.</summary>
        public List<double> Series { get; set; } = new();
    }

    public class DashboardViewModel
    {
        /// <summary>Wylosowany cytat motywacyjny.</summary>
        public Quote? Quote { get; set; }

        public List<LiftSummary> Lifts { get; set; } = new();

        public List<Workout> Recent { get; set; } = new();

        /// <summary>Objętość w bieżącym tygodniu (od poniedziałku).</summary>
        public double WeekVolume { get; set; }

        /// <summary>Objętość ze wszystkich treningów.</summary>
        public double TotalVolume { get; set; }

        public Dictionary<Exercise, double> WeekVolumeByLift { get; set; } = new();
    }
}
