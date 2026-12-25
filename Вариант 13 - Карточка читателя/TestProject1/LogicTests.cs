using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryAdd_DesktopRecordComputesReturnDate()
        {
            ReaderCardService service = new ReaderCardService();
            DateTime issue = new DateTime(2026, 1, 1);

            Assert.True(service.TryAdd("Книга", "Иванов Иван", issue, 14, out _));
            Assert.Equal(new DateTime(2026, 1, 15), service.Records[0].ReturnDate);
            Assert.Contains("вернуть 15.01.2026", service.Records[0].Display);
        }

        [Fact]
        public void TryAdd_MobileRecordWithoutReturnDate()
        {
            ReaderCardService service = new ReaderCardService();

            Assert.True(service.TryAdd("Книга", "Иванов Иван", DateTime.Today, null, out _));
            Assert.Null(service.Records[0].ReturnDate);
            Assert.DoesNotContain("вернуть", service.Records[0].Display);
        }

        [Fact]
        public void TryAdd_RejectsEmptyFieldsAndFutureDate()
        {
            ReaderCardService service = new ReaderCardService();

            Assert.False(service.TryAdd("  ", "Иванов", DateTime.Today, 14, out _));
            Assert.False(service.TryAdd("Книга", "  ", DateTime.Today, 14, out _));
            Assert.False(service.TryAdd("Книга", "Иванов", DateTime.Today.AddDays(1), 14, out _));
            Assert.Empty(service.Records);
        }

        [Fact]
        public void TryParseTerm_ValidatesRange()
        {
            Assert.True(ReaderCardService.TryParseTerm("14", out int days, out _));
            Assert.Equal(14, days);
            Assert.True(ReaderCardService.TryParseTerm("1", out _, out _));
            Assert.True(ReaderCardService.TryParseTerm("365", out _, out _));
            Assert.False(ReaderCardService.TryParseTerm("0", out _, out _));
            Assert.False(ReaderCardService.TryParseTerm("366", out _, out _));
            Assert.False(ReaderCardService.TryParseTerm("abc", out _, out _));
        }

        [Fact]
        public void TryAdd_RejectsBadTerm()
        {
            ReaderCardService service = new ReaderCardService();

            Assert.False(service.TryAdd("Книга", "Иванов", DateTime.Today, 0, out _));
            Assert.False(service.TryAdd("Книга", "Иванов", DateTime.Today, 366, out _));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryAdd_TrimsBookAndReader()
        {
            ReaderCardService service = new ReaderCardService();
            Assert.True(service.TryAdd("  Книга  ", "  Иванов И.И.  ", DateTime.Today, null, out _));
            Assert.Equal("Книга", service.Records[0].BookTitle);
            Assert.Equal("Иванов И.И.", service.Records[0].ReaderName);
        }

        [Fact]
        public void TryAdd_RejectsEmptyBook()
        {
            Assert.False(new ReaderCardService().TryAdd("  ", "Иванов", DateTime.Today, null, out _));
        }

        [Fact]
        public void TryAdd_RejectsEmptyReader()
        {
            Assert.False(new ReaderCardService().TryAdd("Книга", " ", DateTime.Today, null, out _));
        }

        [Fact]
        public void LoanRecord_DisplayWithoutReturnDate()
        {
            LoanRecord record = new LoanRecord { BookTitle = "Книга", ReaderName = "Иванов", IssueDate = new DateTime(2025, 1, 10) };
            Assert.Contains("выдана", record.Display);
            Assert.DoesNotContain("вернуть", record.Display);
        }
}
}
