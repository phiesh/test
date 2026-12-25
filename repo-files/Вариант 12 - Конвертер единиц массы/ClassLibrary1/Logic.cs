using System.Globalization;

namespace ClassLibrary1
{
    public enum MassUnit
    {
        Gram,
        Kilogram,
        Centner,
        Ton
    }

    public static class Logic
    {
        public const MassUnit DefaultFrom = MassUnit.Kilogram;
        public const MassUnit DefaultTo = MassUnit.Gram;

        public static readonly MassUnit[] Units =
        {
            MassUnit.Gram, MassUnit.Kilogram, MassUnit.Centner, MassUnit.Ton
        };

        public static string Name(MassUnit unit)
        {
            if (unit == MassUnit.Gram) return "г";
            if (unit == MassUnit.Kilogram) return "кг";
            if (unit == MassUnit.Centner) return "ц";
            return "т";
        }

        // Коэффициент относительно грамма
        public static decimal Factor(MassUnit unit)
        {
            if (unit == MassUnit.Gram) return 1m;
            if (unit == MassUnit.Kilogram) return 1000m;
            if (unit == MassUnit.Centner) return 100000m;
            return 1000000m;
        }

        // Неотрицательное число; запятая и точка допустимы
        public static bool TryValue(string text, out decimal value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string clean = text.Trim().Replace(',', '.');
            bool ok = decimal.TryParse(clean,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out value);

            if (ok == false) return false;
            return value >= 0;
        }

        // Результат = значение * коэффициент(из) / коэффициент(в)
        public static decimal Convert(decimal value, MassUnit from, MassUnit to)
        {
            return value * Factor(from) / Factor(to);
        }

        public static string Format(decimal value, MassUnit unit)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture) + " " + Name(unit);
        }
    }
}
