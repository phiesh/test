using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void CelsiusToFahrenheit_Formulas()
        {
            Assert.Equal(32, TemperatureLogic.Convert(0, true), 3);
            Assert.Equal(212, TemperatureLogic.Convert(100, true), 3);
            Assert.Equal(97.88, TemperatureLogic.Convert(36.6, true), 2);
        }

        [Fact]
        public void FahrenheitToCelsius_Formulas()
        {
            Assert.Equal(0, TemperatureLogic.Convert(32, false), 3);
            Assert.Equal(100, TemperatureLogic.Convert(212, false), 3);
            Assert.Equal(-40, TemperatureLogic.Convert(-40, true), 3);
            Assert.Equal(-40, TemperatureLogic.Convert(-40, false), 3);
        }

        [Fact]
        public void TryParse_AcceptsNegativeAndDecimal()
        {
            Assert.True(TemperatureLogic.TryParse("-12,5", out double value));
            Assert.Equal(-12.5, value, 3);
            Assert.False(TemperatureLogic.TryParse("abc", out _));
            Assert.False(TemperatureLogic.TryParse("", out _));
        }

        [Fact]
        public void GetSymbol_ReturnsTargetScale()
        {
            Assert.Equal("°F", TemperatureLogic.GetSymbol(true));
            Assert.Equal("°C", TemperatureLogic.GetSymbol(false));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParse_RejectsEmptyAndText()
        {
            Assert.False(TemperatureLogic.TryParse("", out _));
            Assert.False(TemperatureLogic.TryParse("abc", out _));
        }

        [Fact]
        public void TryParse_AcceptsDotDecimal()
        {
            Assert.True(TemperatureLogic.TryParse("12.5", out double value));
            Assert.Equal(12.5, value);
        }

        [Fact]
        public void CelsiusToFahrenheit_MinusForty()
        {
            Assert.Equal(-40, TemperatureLogic.Convert(-40, true), 3);
        }

        [Fact]
        public void FahrenheitToCelsius_Freezing()
        {
            Assert.Equal(0, TemperatureLogic.Convert(32, false), 3);
        }

        [Fact]
        public void GetSymbol_Celsius()
        {
            Assert.Equal("°C", TemperatureLogic.GetSymbol(false));
        }
}
}
