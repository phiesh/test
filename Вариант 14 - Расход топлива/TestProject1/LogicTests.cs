using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Calculate_ConsumptionOnly()
        {
            Assert.True(FuelLogic.TryCalculate("100", "10", "", false, out FuelResult? result, out _));
            Assert.Equal(10m, result!.Consumption);
            Assert.Null(result.TripCost);
        }

        [Fact]
        public void Calculate_ConsumptionWithFraction()
        {
            Assert.True(FuelLogic.TryCalculate("150", "7,5", "", false, out FuelResult? result, out _));
            Assert.Equal(5m, result!.Consumption);
        }

        [Fact]
        public void Calculate_WithPrice()
        {
            Assert.True(FuelLogic.TryCalculate("100", "10", "50", true, out FuelResult? result, out _));
            Assert.Equal(500m, result!.TripCost);
            Assert.Equal(5m, result.CostPerKm);
        }

        [Fact]
        public void Calculate_InvalidPositiveChecks()
        {
            Assert.False(FuelLogic.TryCalculate("0", "10", "", false, out _, out string error));
            Assert.Contains("Расстояние", error);
            Assert.False(FuelLogic.TryCalculate("100", "-1", "", false, out _, out _));
            Assert.False(FuelLogic.TryCalculate("100", "10", "0", true, out _, out _));
            Assert.False(FuelLogic.TryCalculate("abc", "10", "", false, out _, out _));
        }

        [Fact]
        public void Calculate_PriceIgnoredWhenMobile()
        {
            Assert.True(FuelLogic.TryCalculate("100", "10", "abc", false, out FuelResult? result, out _));
            Assert.Equal(10m, result!.Consumption);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParsePositive_RejectsZeroAndNegative()
        {
            Assert.False(FuelLogic.TryParsePositive("0", out _, out _));
            Assert.False(FuelLogic.TryParsePositive("-1", out _, out _));
        }

        [Fact]
        public void TryParsePositive_AcceptsComma()
        {
            Assert.True(FuelLogic.TryParsePositive("12,5", out decimal value, out _));
            Assert.Equal(12.5m, value);
        }

        [Fact]
        public void Calculate_RejectsZeroDistance()
        {
            Assert.False(FuelLogic.TryCalculate("0", "10", null, false, out _, out _));
        }

        [Fact]
        public void Calculate_RejectsNegativeFuel()
        {
            Assert.False(FuelLogic.TryCalculate("10", "-2", null, false, out _, out _));
        }
}
}
