using System.Globalization;

namespace ClassLibrary1
{
    public static class CalculatorLogic
    {
        public static string[] DesktopOperations => new[] { "+", "−", "×", "÷" };

        public static string[] MobileOperations => new[] { "+", "−" };

        public static bool TryCalculate(string? aText, string? bText, string operation, out decimal result, out string error)
        {
            error = string.Empty;
            result = 0m;

            if (!TryParseNumber(aText, out decimal a))
            {
                error = "Введите первое число.";
                return false;
            }

            if (!TryParseNumber(bText, out decimal b))
            {
                error = "Введите второе число.";
                return false;
            }

            try
            {
                switch (operation)
                {
                    case "+":
                        result = a + b;
                        return true;
                    case "−":
                        result = a - b;
                        return true;
                    case "×":
                        result = a * b;
                        return true;
                    case "÷":
                        if (b == 0m)
                        {
                            error = "Деление на ноль запрещено.";
                            return false;
                        }

                        result = a / b;
                        return true;
                    default:
                        error = "Выберите операцию.";
                        return false;
                }
            }
            catch (OverflowException)
            {
                error = "Переполнение результата.";
                return false;
            }
        }

        private static bool TryParseNumber(string? text, out decimal value)
        {
            value = 0m;

            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');
            return decimal.TryParse(normalized,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value);
        }
    }
}
