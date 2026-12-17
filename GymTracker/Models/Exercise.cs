using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models
{
    public enum Exercise
    {
        [Display(Name = "Przysiad")]
        Squat = 0,

        [Display(Name = "Wyciskanie")]
        Bench = 1,

        [Display(Name = "Martwy ciąg")]
        Deadlift = 2,

        [Display(Name = "OHP")]
        Ohp = 3
    }

    public static class ExerciseExtensions
    {
        /// <summary>Wszystkie ćwiczenia w kolejności wyświetlania.</summary>
        public static IReadOnlyList<Exercise> All { get; } = Enum.GetValues<Exercise>();

        /// <summary>Polska nazwa ćwiczenia.</summary>
        public static string Label(this Exercise exercise) => exercise switch
        {
            Exercise.Squat => "Przysiad",
            Exercise.Bench => "Wyciskanie",
            Exercise.Deadlift => "Martwy ciąg",
            Exercise.Ohp => "OHP",
            _ => exercise.ToString()
        };

        /// <summary>Klucz używany w CSS (kolor ćwiczenia) i w skryptach.</summary>
        public static string Key(this Exercise exercise) => exercise.ToString().ToLowerInvariant();
    }
}
