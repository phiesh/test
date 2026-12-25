namespace ClassLibrary1
{
    public class LoanRecord
    {
        public string BookTitle { get; set; } = string.Empty;

        public string ReaderName { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Display
        {
            get
            {
                string text = $"{BookTitle} — {ReaderName} — выдана {IssueDate:dd.MM.yyyy}";
                return ReturnDate.HasValue ? text + $", вернуть {ReturnDate.Value:dd.MM.yyyy}" : text;
            }
        }
    }

    public class ReaderCardService
    {
        public List<LoanRecord> Records { get; } = new List<LoanRecord>();

        public static bool TryParseTerm(string? text, out int days, out string error)
        {
            error = string.Empty;

            if (!int.TryParse(text?.Trim(), out days) || days < 1 || days > 365)
            {
                error = "Срок возврата — целое число от 1 до 365 дней.";
                return false;
            }

            return true;
        }

        public bool TryAdd(string? book, string? reader, DateTime issueDate, int? returnTermDays, out string error)
        {
            error = string.Empty;
            string cleanBook = (book ?? string.Empty).Trim();
            string cleanReader = (reader ?? string.Empty).Trim();

            if (cleanBook.Length == 0)
            {
                error = "Введите название книги.";
                return false;
            }

            if (cleanReader.Length == 0)
            {
                error = "Введите ФИО читателя.";
                return false;
            }

            if (issueDate.Date > DateTime.Today)
            {
                error = "Дата выдачи не может быть позже текущей.";
                return false;
            }

            DateTime? returnDate = null;

            if (returnTermDays.HasValue)
            {
                if (returnTermDays.Value < 1 || returnTermDays.Value > 365)
                {
                    error = "Срок возврата — целое число от 1 до 365 дней.";
                    return false;
                }

                returnDate = issueDate.Date.AddDays(returnTermDays.Value);
            }

            Records.Add(new LoanRecord
            {
                BookTitle = cleanBook,
                ReaderName = cleanReader,
                IssueDate = issueDate.Date,
                ReturnDate = returnDate
            });

            return true;
        }
    }
}
