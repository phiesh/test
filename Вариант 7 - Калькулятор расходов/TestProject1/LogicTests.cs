using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryAdd_ValidExpense()
        {
            ExpenseBook book = new ExpenseBook();

            Assert.True(book.TryAdd("250,50", "Еда", DateTime.Today, "Обед", out _));
            Assert.Single(book.Items);
            Assert.Equal(250.50m, book.Items[0].Amount);
            Assert.Equal("Еда", book.Items[0].Category);
            Assert.Equal("Обед", book.Items[0].Description);
        }

        [Fact]
        public void TryAdd_InvalidAmountOrCategoryOrDate()
        {
            ExpenseBook book = new ExpenseBook();

            Assert.False(book.TryAdd("0", "Еда", DateTime.Today, "", out _));
            Assert.False(book.TryAdd("-5", "Еда", DateTime.Today, "", out _));
            Assert.False(book.TryAdd("10,555", "Еда", DateTime.Today, "", out _));
            Assert.False(book.TryAdd("abc", "Еда", DateTime.Today, "", out _));
            Assert.False(book.TryAdd("100", "Игрушки", DateTime.Today, "", out _));
            Assert.False(book.TryAdd("100", "Еда", DateTime.Today.AddDays(1), "", out _));
            Assert.Empty(book.Items);
        }

        [Fact]
        public void TryAdd_DescriptionIsOptional()
        {
            ExpenseBook book = new ExpenseBook();

            Assert.True(book.TryAdd("100", "Транспорт", DateTime.Today, "  ", out _));
            Assert.Equal(string.Empty, book.Items[0].Description);
        }

        [Fact]
        public void Items_SortedByDateDescending()
        {
            ExpenseBook book = new ExpenseBook();
            DateTime today = DateTime.Today;

            book.TryAdd("100", "Еда", today.AddDays(-2), "Старый", out _);
            book.TryAdd("200", "Еда", today, "Новый", out _);
            book.TryAdd("150", "Еда", today.AddDays(-1), "Средний", out _);

            Assert.Equal("Новый", book.Items[0].Description);
            Assert.Equal("Средний", book.Items[1].Description);
            Assert.Equal("Старый", book.Items[2].Description);
        }

        [Fact]
        public void Remove_SelectedAndWithoutSelection()
        {
            ExpenseBook book = new ExpenseBook();
            book.TryAdd("100", "Еда", DateTime.Today, "", out _);

            Assert.False(book.Remove(null));
            Assert.True(book.Remove(book.Items[0]));
            Assert.Empty(book.Items);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParseAmount_CommaAccepted()
        {
            Assert.True(ExpenseBook.TryParseAmount("12,5", out decimal amount, out _));
            Assert.Equal(12.5m, amount);
        }

        [Fact]
        public void TryParseAmount_RejectsNonPositive()
        {
            Assert.False(ExpenseBook.TryParseAmount("0", out _, out _));
            Assert.False(ExpenseBook.TryParseAmount("-1", out _, out _));
        }

        [Fact]
        public void TryParseAmount_RejectsMoreThanTwoDecimals()
        {
            Assert.False(ExpenseBook.TryParseAmount("1.234", out _, out _));
        }

        [Fact]
        public void Remove_Null_ReturnsFalse()
        {
            Assert.False(new ExpenseBook().Remove(null));
        }
}
}
