using System.Globalization;

namespace ClassLibrary1
{
    public static class BmiLogic
    {
        private static bool TryParsePositive(string? text, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !double.IsNaN(value) && !double.IsInfinity(value) && value > 0;
        }

        public static bool TryCalculate(string? massText, string? heightText, bool heightInCentimeters,
            out double bmi, out string error)
        {
            error = string.Empty;
            bmi = 0;

            if (!TryParsePositive(massText, out double mass))
            {
                error = "Введите положительную массу (кг).";
                return false;
            }

            if (!TryParsePositive(heightText, out double height))
            {
                error = "Введите положительный рост.";
                return false;
            }

            if (heightInCentimeters)
            {
                height /= 100;
            }

            bmi = mass / (height * height);

            if (double.IsNaN(bmi) || double.IsInfinity(bmi))
            {
                error = "Некорректные данные.";
                return false;
            }

            return true;
        }

        public static string GetCategory(double bmi)
        {
            if (bmi <= 16) return "Выраженный дефицит";
            if (bmi < 18.5) return "Недостаточная масса";
            if (bmi < 25) return "Норма";
            if (bmi < 30) return "Избыточная масса";
            if (bmi < 35) return "Ожирение I степени";
            if (bmi < 40) return "Ожирение II степени";
            return "Ожирение III степени";
        }
    }
}
