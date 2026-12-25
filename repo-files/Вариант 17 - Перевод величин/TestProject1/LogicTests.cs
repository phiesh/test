using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        private static UnitOption Unit(string name)
        {
            return ConverterLogic.MassUnits.Concat(ConverterLogic.DistanceUnits).First(u => u.Name == name);
        }

        [Fact]
        public void MassConversions()
        {
            Assert.Equal(1000m, ConverterLogic.Convert(1m, Unit("т"), Unit("кг")));
            Assert.Equal(1000m, ConverterLogic.Convert(1m, Unit("кг"), Unit("г")));
            Assert.Equal(0.001m, ConverterLogic.Convert(1m, Unit("мг"), Unit("г")));
        }

        [Fact]
        public void DistanceConversions()
        {
            Assert.Equal(1000m, ConverterLogic.Convert(1m, Unit("км"), Unit("м")));
            Assert.Equal(10m, ConverterLogic.Convert(1m, Unit("дм"), Unit("см")));
        }

        [Fact]
        public void SameUnit_ReturnsSameValue()
        {
            Assert.Equal(12.5m, ConverterLogic.Convert(12.5m, Unit("кг"), Unit("кг")));
        }

        [Fact]
        public void DifferentCategories_Throw()
        {
            Assert.Throws<ArgumentException>(() => ConverterLogic.Convert(1m, Unit("кг"), Unit("км")));
        }

        [Fact]
        public void TryParseNonNegative_Validates()
        {
            Assert.True(ConverterLogic.TryParseNonNegative("2,5", out decimal value, out _));
            Assert.Equal(2.5m, value);
            Assert.True(ConverterLogic.TryParseNonNegative("0", out _, out _));
            Assert.False(ConverterLogic.TryParseNonNegative("-1", out _, out _));
            Assert.False(ConverterLogic.TryParseNonNegative("abc", out _, out _));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryParseNonNegative_AcceptsZeroAndComma()
        {
            Assert.True(ConverterLogic.TryParseNonNegative("0", out decimal zero, out _));
            Assert.Equal(0m, zero);
            Assert.True(ConverterLogic.TryParseNonNegative("2,5", out decimal value, out _));
            Assert.Equal(2.5m, value);
        }

        [Fact]
        public void TryParseNonNegative_RejectsNegativeAndText()
        {
            Assert.False(ConverterLogic.TryParseNonNegative("-1", out _, out _));
            Assert.False(ConverterLogic.TryParseNonNegative("abc", out _, out _));
        }

        [Fact]
        public void MassUnits_HaveFiveUnits()
        {
            Assert.Equal(5, ConverterLogic.MassUnits.Length);
        }

        [Fact]
        public void DistanceUnits_HaveFiveUnits()
        {
            Assert.Equal(5, ConverterLogic.DistanceUnits.Length);
        }
}
}
