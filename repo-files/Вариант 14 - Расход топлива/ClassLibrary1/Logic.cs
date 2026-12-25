using System.Globalization;

namespace ClassLibrary1
{
    public class FuelResult
    {
        public decimal Consumption { get; set; }

        public decimal? TripCost { get; set; }

        public decimal? CostPerKm { get; set; }
    }

    public static class FuelLogic
    {
        public static bool TryParsePositive(string? text, out decimal value, out string error)
        {
            error = string.Empty;
            value = 0m;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите число.";
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');

            if (!decimal.TryParse(normalized,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out value))
            {
                error = "Введите число.";
                return false;
            }

            if (value <= 0)
            {
                error = "Значение должно быть положительным.";
                return false;
            }

            return true;
        }

        public static bool TryCalculate(string? distanceText, string? fuelText, string? priceText,
            bool withPrice, out FuelResult? result, out string error)
        {
            result = null;

            if (!TryParsePositive(distanceText, out decimal distance, out error))
            {
                error = "Расстояние (км): " + error;
                return false;
            }

            if (!TryParsePositive(fuelText, out decimal fuel, out error))
            {
                error = "Топливо (л): " + error;
                return false;
            }

            FuelResult fuelResult = new FuelResult
            {
                Consumption = fuel / distance * 100m
            };

            if (withPrice)
            {
                if (!TryParsePositive(priceText, out decimal price, out error))
                {
                    error = "Цена топлива (руб./л): " + error;
                    return false;
                }

                decimal tripCost = fuel * price;
                fuelResult.TripCost = tripCost;
                fuelResult.CostPerKm = tripCost / distance;
            }

            result = fuelResult;
            return true;
        }
    }
}
