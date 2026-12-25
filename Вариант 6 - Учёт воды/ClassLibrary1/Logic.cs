namespace ClassLibrary1
{
    public class WaterTrackerService
    {
        public int TotalMl { get; private set; }

        public int DailyNormMl { get; private set; } = 2000;

        public double Percent => DailyNormMl > 0 ? (double)TotalMl * 100 / DailyNormMl : 0;

        public bool Add(int ml)
        {
            if (ml <= 0)
            {
                return false;
            }

            TotalMl += ml;
            return true;
        }

        public bool TryAdd(string? text, out string error)
        {
            error = string.Empty;

            if (!int.TryParse(text?.Trim(), out int ml) || ml <= 0)
            {
                error = "Введите положительное целое число миллилитров.";
                return false;
            }

            TotalMl += ml;
            return true;
        }

        public bool TrySetNorm(string? text, out string error)
        {
            error = string.Empty;

            if (!int.TryParse(text?.Trim(), out int norm) || norm <= 0)
            {
                error = "Норма должна быть положительным целым числом.";
                return false;
            }

            DailyNormMl = norm;
            return true;
        }
    }
}
