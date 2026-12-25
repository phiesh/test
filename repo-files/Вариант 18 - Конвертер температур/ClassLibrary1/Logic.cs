using System.Globalization;

namespace ClassLibrary1
{
    public static class TemperatureLogic
    {
        public static bool TryParse(string? text, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        public static double Convert(double value, bool celsiusToFahrenheit)
        {
            return celsiusToFahrenheit ? value * 9 / 5 + 32 : (value - 32) * 5 / 9;
        }

        public static string GetSymbol(bool celsiusToFahrenheit)
        {
            return celsiusToFahrenheit ? "°F" : "°C";
        }
    }
}
