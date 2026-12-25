using System.Globalization;

namespace ClassLibrary1
{
    public class Expense
    {
        public decimal Amount { get; set; }

        public string Category { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Display => $"{Date:dd.MM.yyyy} | {Category} | {Amount:0.##} ₽ | {Description}";
    }

    public class ExpenseBook
    {
        public static readonly string[] Categories = { "Еда", "Транспорт", "Развлечения" };

        public List<Expense> Items { get; } = new List<Expense>();

        public bool TryAdd(string? amountText, string? category, DateTime date, string? description, out string error)
        {
            error = string.Empty;

            if (!TryParseAmount(amountText, out decimal amount, out error))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(category) || !Categories.Contains(category))
            {
                error = "Выберите категорию.";
                return false;
            }

            if (date.Date > DateTime.Today)
            {
                error = "Дата не может быть позже текущей.";
                return false;
            }

            Items.Add(new Expense
            {
                Amount = amount,
                Category = category,
                Date = date.Date,
                Description = (description ?? string.Empty).Trim()
            });

            Items.Sort((a, b) => b.Date.CompareTo(a.Date));
            return true;
        }

        public bool Remove(Expense? item)
        {
            return item != null && Items.Remove(item);
        }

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
            bool parsed = decimal.TryParse(normalized,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out amount);

            if (!parsed)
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
    }
}
