using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Calculate_Meters_AndCategory()
        {
            Assert.True(BmiLogic.TryCalculate("70", "1,75", false, out double bmi, out _));
            Assert.Equal(22.86, bmi, 2);
            Assert.Equal("Норма", BmiLogic.GetCategory(bmi));
        }

        [Fact]
        public void Calculate_Centimeters_ConvertsToMeters()
        {
            Assert.True(BmiLogic.TryCalculate("70", "175", true, out double bmi, out _));
            Assert.Equal(22.86, bmi, 2);
        }

        [Fact]
        public void Calculate_RejectsNonPositiveOrText()
        {
            Assert.False(BmiLogic.TryCalculate("0", "1.75", false, out _, out string massError));
            Assert.NotEqual(string.Empty, massError);
            Assert.False(BmiLogic.TryCalculate("70", "-1.75", false, out _, out _));
            Assert.False(BmiLogic.TryCalculate("abc", "1.75", false, out _, out _));
        }

        [Fact]
        public void GetCategory_Boundaries()
        {
            Assert.Equal("Выраженный дефицит", BmiLogic.GetCategory(16));
            Assert.Equal("Недостаточная масса", BmiLogic.GetCategory(16.1));
            Assert.Equal("Норма", BmiLogic.GetCategory(18.5));
            Assert.Equal("Норма", BmiLogic.GetCategory(24.9));
            Assert.Equal("Избыточная масса", BmiLogic.GetCategory(25));
            Assert.Equal("Ожирение I степени", BmiLogic.GetCategory(30));
            Assert.Equal("Ожирение II степени", BmiLogic.GetCategory(35));
            Assert.Equal("Ожирение III степени", BmiLogic.GetCategory(40));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void Calculate_RejectsEmptyHeight()
        {
            Assert.False(BmiLogic.TryCalculate("70", " ", false, out _, out _));
        }

        [Fact]
        public void Calculate_RejectsNegativeMass()
        {
            Assert.False(BmiLogic.TryCalculate("-70", "1,75", false, out _, out _));
        }

        [Fact]
        public void Calculate_AcceptsCommaDecimal()
        {
            Assert.True(BmiLogic.TryCalculate("70,5", "1,75", false, out double bmi, out _));
            Assert.True(bmi > 22 && bmi < 24);
        }

        [Fact]
        public void GetCategory_AtDeficitBoundary()
        {
            Assert.Equal("Выраженный дефицит", BmiLogic.GetCategory(16));
        }

        [Fact]
        public void GetCategory_HighObesity()
        {
            Assert.Equal("Ожирение III степени", BmiLogic.GetCategory(40));
        }
}
}
