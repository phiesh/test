using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void Square_Perimeter()
        {
            Assert.True(PerimeterLogic.TryCalculate(FigureType.Square, new[] { 5.0 }, out double perimeter, out _));
            Assert.Equal(20, perimeter, 3);
        }

        [Fact]
        public void Rectangle_Perimeter()
        {
            Assert.True(PerimeterLogic.TryCalculate(FigureType.Rectangle, new[] { 3.0, 4.0 }, out double perimeter, out _));
            Assert.Equal(14, perimeter, 3);
        }

        [Fact]
        public void Triangle_Perimeter()
        {
            Assert.True(PerimeterLogic.TryCalculate(FigureType.Triangle, new[] { 3.0, 4.0, 5.0 }, out double perimeter, out _));
            Assert.Equal(12, perimeter, 3);
        }

        [Fact]
        public void Triangle_Inequality_IsChecked()
        {
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Triangle, new[] { 1.0, 2.0, 3.0 }, out _, out string error));
            Assert.Contains("не существует", error);
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Triangle, new[] { 1.0, 1.0, 3.0 }, out _, out _));
        }

        [Fact]
        public void TryCalculate_RejectsNonPositiveAndMissingValues()
        {
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Square, new[] { 0.0 }, out _, out _));
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Rectangle, new[] { 3.0 }, out _, out _));
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Triangle, new[] { -3.0, 4.0, 5.0 }, out _, out _));
        }

        [Fact]
        public void LabelsAndFormulas_MatchFigures()
        {
            Assert.Single(PerimeterLogic.GetLabels(FigureType.Square));
            Assert.Equal(2, PerimeterLogic.GetLabels(FigureType.Rectangle).Length);
            Assert.Equal(3, PerimeterLogic.GetLabels(FigureType.Triangle).Length);
            Assert.Contains("4a", PerimeterLogic.GetFormula(FigureType.Square));
            Assert.Contains("a + b + c", PerimeterLogic.GetFormula(FigureType.Triangle));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void Names_HasThreeFigures()
        {
            Assert.Equal(3, PerimeterLogic.Names.Length);
        }

        [Fact]
        public void TryCalculate_RejectsMissingValues()
        {
            Assert.False(PerimeterLogic.TryCalculate(FigureType.Triangle, new[] { 3.0, 4.0 }, out _, out _));
        }

        [Fact]
        public void GetFormula_Triangle()
        {
            Assert.Equal("P = a + b + c", PerimeterLogic.GetFormula(FigureType.Triangle));
        }
}
}
