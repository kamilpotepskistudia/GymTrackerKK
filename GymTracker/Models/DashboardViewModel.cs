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
        public List<LiftSummary> Lifts { get; set; } = new();

        public List<Workout> Recent { get; set; } = new();
    }
}
