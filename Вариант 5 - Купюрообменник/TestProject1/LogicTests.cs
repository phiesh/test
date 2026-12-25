using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Calculate_GreedyExample_FromTask()
        {
            bool ok = CashExchangeLogic.TryCalculate("600", new[] { 500m, 200m }, out ExchangeResult? result, out _);

            Assert.True(ok);
            Assert.Equal(1, result!.Lines[0].Count);
            Assert.Equal(500m, result.Lines[0].Total);
            Assert.Equal(0, result.Lines[1].Count);
            Assert.Equal(100m, result.Remainder);
        }

        [Fact]
        public void Calculate_SortsDenominationsDescending()
        {
            bool ok = CashExchangeLogic.TryCalculate("750", new[] { 100m, 500m }, out ExchangeResult? result, out _);

            Assert.True(ok);
            Assert.Equal(500m, result!.Lines[0].Denomination);
            Assert.Equal(1, result.Lines[0].Count);
            Assert.Equal(2, result.Lines[1].Count);
            Assert.Equal(50m, result.Remainder);
        }

        [Fact]
        public void Calculate_RejectsInvalidAmountAndEmptySelection()
        {
            Assert.False(CashExchangeLogic.TryCalculate("0", new[] { 100m }, out _, out string zeroError));
            Assert.NotEqual(string.Empty, zeroError);
            Assert.False(CashExchangeLogic.TryCalculate("10,555", new[] { 100m }, out _, out string decimalsError));
            Assert.NotEqual(string.Empty, decimalsError);
            Assert.False(CashExchangeLogic.TryCalculate("abc", new[] { 100m }, out _, out _));
            Assert.False(CashExchangeLogic.TryCalculate("500", Array.Empty<decimal>(), out _, out string selectionError));
            Assert.NotEqual(string.Empty, selectionError);
        }

        [Fact]
        public void Calculate_RemainderWhenSmallestSelected()
        {
            bool ok = CashExchangeLogic.TryCalculate("125,50", new[] { 100m }, out ExchangeResult? result, out _);

            Assert.True(ok);
            Assert.Equal(1, result!.Lines[0].Count);
            Assert.Equal(25.50m, result.Remainder);
        }

        [Fact]
        public void FormatResult_ContainsRemainderAndLines()
        {
            CashExchangeLogic.TryCalculate("600", new[] { 500m, 200m }, out ExchangeResult? result, out _);
            string text = CashExchangeLogic.FormatResult(result!);

            Assert.Contains("500 ₽ × 1", text);
            Assert.Contains("Остаток: 100", text);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParseAmount_NormalizesComma()
        {
            Assert.True(CashExchangeLogic.TryParseAmount("12,50", out decimal amount, out _));
            Assert.Equal(12.50m, amount);
        }

        [Fact]
        public void TryParseAmount_RejectsMoreThanTwoDecimals()
        {
            Assert.False(CashExchangeLogic.TryParseAmount("10.001", out _, out _));
        }

        [Fact]
        public void TryParseAmount_RejectsNonPositive()
        {
            Assert.False(CashExchangeLogic.TryParseAmount("0", out _, out _));
            Assert.False(CashExchangeLogic.TryParseAmount("-5", out _, out _));
        }

        [Fact]
        public void TryCalculate_RejectsUnknownDenominations()
        {
            Assert.False(CashExchangeLogic.TryCalculate("500", new[] { 123m }, out _, out _));
        }
}
}
