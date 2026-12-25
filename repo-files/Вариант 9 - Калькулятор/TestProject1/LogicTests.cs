using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Add_WorksWithDecimalsAndNegative()
        {
            Assert.True(CalculatorLogic.TryCalculate("2,5", "-3", "+", out decimal result, out _));
            Assert.Equal(-0.5m, result);
        }

        [Fact]
        public void SubtractAndZero_AreSupported()
        {
            Assert.True(CalculatorLogic.TryCalculate("0", "5", "−", out decimal result, out _));
            Assert.Equal(-5m, result);
        }

        [Fact]
        public void MultiplyAndDivide_AreSupported()
        {
            Assert.True(CalculatorLogic.TryCalculate("6", "7", "×", out decimal product, out _));
            Assert.Equal(42m, product);
            Assert.True(CalculatorLogic.TryCalculate("9", "2", "÷", out decimal quotient, out _));
            Assert.Equal(4.5m, quotient);
        }

        [Fact]
        public void DivisionByZero_ReturnsError()
        {
            Assert.False(CalculatorLogic.TryCalculate("5", "0", "÷", out _, out string error));
            Assert.Contains("ноль", error);
        }

        [Fact]
        public void InvalidInput_DoesNotCalculate()
        {
            Assert.False(CalculatorLogic.TryCalculate("", "5", "+", out _, out _));
            Assert.False(CalculatorLogic.TryCalculate("abc", "5", "+", out _, out _));
            Assert.False(CalculatorLogic.TryCalculate("5", "", "+", out _, out _));
        }

        [Fact]
        public void MobileOperations_OnlyAddAndSubtract()
        {
            Assert.Equal(new[] { "+", "−" }, CalculatorLogic.MobileOperations);
            Assert.Contains("×", CalculatorLogic.DesktopOperations);
            Assert.Contains("÷", CalculatorLogic.DesktopOperations);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void UnknownOperation_ReturnsError()
        {
            Assert.False(CalculatorLogic.TryCalculate("2", "3", "^", out _, out _));
        }

        [Fact]
        public void CommaDecimals_AreSupported()
        {
            Assert.True(CalculatorLogic.TryCalculate("2,5", "1,5", "+", out decimal result, out _));
            Assert.Equal(4m, result);
        }

        [Fact]
        public void Overflow_ReturnsError()
        {
            Assert.False(CalculatorLogic.TryCalculate("79228162514264337593543950335", "1", "+", out _, out _));
        }
}
}
