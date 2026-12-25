using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Rectangle_Area()
        {
            Assert.True(AreaLogic.TryCalculate(FigureType.Rectangle, new[] { 3.0, 4.0 }, out double area, out _));
            Assert.Equal(12, area, 3);
        }

        [Fact]
        public void Triangle_Area()
        {
            Assert.True(AreaLogic.TryCalculate(FigureType.Triangle, new[] { 6.0, 4.0 }, out double area, out _));
            Assert.Equal(12, area, 3);
        }

        [Fact]
        public void Parallelogram_Area()
        {
            Assert.True(AreaLogic.TryCalculate(FigureType.Parallelogram, new[] { 5.0, 3.0 }, out double area, out _));
            Assert.Equal(15, area, 3);
        }

        [Fact]
        public void Trapezoid_Area()
        {
            Assert.True(AreaLogic.TryCalculate(FigureType.Trapezoid, new[] { 4.0, 6.0, 5.0 }, out double area, out _));
            Assert.Equal(25, area, 3);
        }

        [Fact]
        public void Rhombus_Area()
        {
            Assert.True(AreaLogic.TryCalculate(FigureType.Rhombus, new[] { 6.0, 8.0 }, out double area, out _));
            Assert.Equal(24, area, 3);
        }

        [Fact]
        public void TryCalculate_RejectsNonPositiveAndMissingValues()
        {
            Assert.False(AreaLogic.TryCalculate(FigureType.Rectangle, new[] { 0.0, 4.0 }, out _, out string error));
            Assert.NotEqual(string.Empty, error);
            Assert.False(AreaLogic.TryCalculate(FigureType.Rectangle, new[] { -1.0, 4.0 }, out _, out _));
            Assert.False(AreaLogic.TryCalculate(FigureType.Trapezoid, new[] { 4.0, 6.0 }, out _, out _));
        }

        [Fact]
        public void LabelsAndFormulas_MatchFigures()
        {
            Assert.Equal(2, AreaLogic.GetLabels(FigureType.Rectangle).Length);
            Assert.Equal(3, AreaLogic.GetLabels(FigureType.Trapezoid).Length);
            Assert.Contains("a × b", AreaLogic.GetFormula(FigureType.Rectangle));
            Assert.Contains("d1 × d2", AreaLogic.GetFormula(FigureType.Rhombus));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void Names_HasFiveFigures()
        {
            Assert.Equal(5, AreaLogic.Names.Length);
        }

        [Fact]
        public void Trapezoid_HasThreeParametersAndFormula()
        {
            Assert.Equal(3, AreaLogic.GetLabels(FigureType.Trapezoid).Length);
            Assert.Equal("S = (a + b) × h / 2", AreaLogic.GetFormula(FigureType.Trapezoid));
        }
}
}
