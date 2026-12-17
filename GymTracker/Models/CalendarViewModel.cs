namespace GymTracker.Models
{
    public class CalendarViewModel
    {
        public int Year { get; set; }

        public int Month { get; set; }

        /// <summary>Nazwa miesiąca, np. "Listopad 2026".</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Liczba pustych pól przed 1. dniem miesiąca (tydzień od poniedziałku).</summary>
        public int LeadingBlanks { get; set; }

        public int DaysInMonth { get; set; }

        /// <summary>Ćwiczenia wykonane w poszczególne dni miesiąca (klucz: numer dnia).</summary>
        public Dictionary<int, List<Exercise>> LiftsByDay { get; set; } = new();

        public DateTime PreviousMonth { get; set; }

        public DateTime NextMonth { get; set; }

        public DateTime? SelectedDay { get; set; }

        public List<Workout> SelectedWorkouts { get; set; } = new();
    }
}
