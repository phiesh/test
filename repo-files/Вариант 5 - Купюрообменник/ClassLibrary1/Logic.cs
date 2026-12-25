using System.Globalization;

namespace ClassLibrary1
{
    public class DenominationLine
    {
        public decimal Denomination { get; set; }

        public int Count { get; set; }

        public decimal Total { get; set; }
    }

    public class ExchangeResult
    {
        public decimal OriginalAmount { get; set; }

        public List<DenominationLine> Lines { get; } = new List<DenominationLine>();

        public decimal Remainder { get; set; }
    }

    public static class CashExchangeLogic
    {
        public static readonly decimal[] Allowed = { 50m, 100m, 200m, 500m, 1000m, 2000m, 5000m };

        public static bool TryParseAmount(string? text, out decimal amount, out string error)
        {
            error = string.Empty;
            amount = 0m;

            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите сумму.";
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');

            if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out amount))
            {
                error = "Введите число.";
                return false;
            }

            if (amount <= 0)
            {
                error = "Сумма должна быть положительной.";
                return false;
            }

            if (decimal.Round(amount, 2) != amount)
            {
                error = "Допускается не более двух знаков после запятой.";
                return false;
            }

            return true;
        }

        public static bool TryCalculate(string? amountText, IEnumerable<decimal> selected,
            out ExchangeResult? result, out string error)
        {
            result = null;

            if (!TryParseAmount(amountText, out decimal amount, out error))
            {
                return false;
            }

            List<decimal> denominations = selected
                .Where(d => Allowed.Contains(d))
                .Distinct()
                .OrderByDescending(d => d)
                .ToList();

            if (denominations.Count == 0)
            {
                error = "Выберите хотя бы один номинал.";
                return false;
            }

            ExchangeResult exchange = new ExchangeResult { OriginalAmount = amount };
            decimal rest = amount;

            foreach (decimal denomination in denominations)
            {
                int count = (int)(rest / denomination);
                decimal total = count * denomination;
                rest = decimal.Round(rest - total, 2);

                exchange.Lines.Add(new DenominationLine
                {
                    Denomination = denomination,
                    Count = count,
                    Total = total
                });
            }

            exchange.Remainder = rest;
            result = exchange;
            return true;
        }

        public static string FormatResult(ExchangeResult result)
        {
            string lines = string.Join("\n", result.Lines.Select(line =>
                $"{line.Denomination:0} ₽ × {line.Count} = {line.Total:0} ₽"));

            return lines + $"\nОстаток: {result.Remainder:0.##} ₽";
        }
    }
}
