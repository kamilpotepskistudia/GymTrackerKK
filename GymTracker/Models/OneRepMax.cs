namespace GymTracker.Models
{
    public static class OneRepMax
    {
        /// <summary>
        /// Szacowany ciężar maksymalny na jedno powtórzenie (wzór Epleya):
        /// 1RM = ciężar × (1 + powtórzenia / 30).
        /// </summary>
        public static double Estimate(double weight, int reps)
        {
            return reps <= 1 ? weight : Math.Round(weight * (1 + reps / 30.0), 1);
        }
    }
}
