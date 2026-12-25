using System.Globalization;

namespace ClassLibrary1
{
    public class UnitOption
    {
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Factor { get; set; }

        public override string ToString() => Name;
    }

    public static class ConverterLogic
    {
        public static readonly UnitOption[] MassUnits =
        {
            new UnitOption { Name = "мг", Category = "Масса", Factor = 0.001m },
            new UnitOption { Name = "г", Category = "Масса", Factor = 1m },
            new UnitOption { Name = "кг", Category = "Масса", Factor = 1000m },
            new UnitOption { Name = "ц", Category = "Масса", Factor = 100000m },
            new UnitOption { Name = "т", Category = "Масса", Factor = 1000000m }
        };

        public static readonly UnitOption[] DistanceUnits =
        {
            new UnitOption { Name = "мм", Category = "Расстояние", Factor = 0.001m },
            new UnitOption { Name = "см", Category = "Расстояние", Factor = 0.01m },
            new UnitOption { Name = "дм", Category = "Расстояние", Factor = 0.1m },
            new UnitOption { Name = "м", Category = "Расстояние", Factor = 1m },
            new UnitOption { Name = "км", Category = "Расстояние", Factor = 1000m }
        };

        public static bool TryParseNonNegative(string? text, out decimal value, out string error)
        {
            error = string.Empty;
            value = 0m;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите значение.";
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

            if (value < 0)
            {
                error = "Значение не может быть отрицательным.";
                return false;
            }

            return true;
        }

        public static decimal Convert(decimal value, UnitOption from, UnitOption to)
        {
            if (from.Category != to.Category)
            {
                throw new ArgumentException("Единицы относятся к разным категориям.");
            }

            return value * from.Factor / to.Factor;
        }
    }
}
