namespace GymTracker.Models
{
    public static class Roles
    {
        public const string Admin = "Admin";
    }

    /// <summary>Nazwy polityk autoryzacji (rejestrowane w Program.cs).</summary>
    public static class Policies
    {
        /// <summary>
        /// Dziennik treningowy: zalogowany użytkownik bez roli Admin.
        /// Konto administratora służy wyłącznie do zarządzania kontami.
        /// </summary>
        public const string Trainee = "Trainee";
    }
}
