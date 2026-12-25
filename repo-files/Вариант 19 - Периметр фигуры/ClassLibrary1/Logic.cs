namespace ClassLibrary1
{
    public enum FigureType
    {
        Square,
        Rectangle,
        Triangle
    }

    public static class PerimeterLogic
    {
        public static string[] Names => new[] { "Квадрат", "Прямоугольник", "Треугольник" };

        public static string[] GetLabels(FigureType figure)
        {
            return figure switch
            {
                FigureType.Square => new[] { "a" },
                FigureType.Rectangle => new[] { "a", "b" },
                _ => new[] { "a", "b", "c" }
            };
        }

        public static string GetFormula(FigureType figure)
        {
            return figure switch
            {
                FigureType.Square => "P = 4a",
                FigureType.Rectangle => "P = 2(a + b)",
                _ => "P = a + b + c"
            };
        }

        public static bool TryCalculate(FigureType figure, double[] values, out double perimeter, out string error)
        {
            perimeter = 0;
            error = string.Empty;
            int need = GetLabels(figure).Length;

            if (values == null || values.Length < need)
            {
                error = "Заполните все стороны фигуры.";
                return false;
            }

            for (int i = 0; i < need; i++)
            {
                if (double.IsNaN(values[i]) || double.IsInfinity(values[i]) || values[i] <= 0)
                {
                    error = "Все стороны должны быть положительными числами.";
                    return false;
                }
            }

            if (figure == FigureType.Triangle &&
                !(values[0] + values[1] > values[2] &&
                  values[0] + values[2] > values[1] &&
                  values[1] + values[2] > values[0]))
            {
                error = "Треугольник с такими сторонами не существует.";
                return false;
            }

            perimeter = figure switch
            {
                FigureType.Square => 4 * values[0],
                FigureType.Rectangle => 2 * (values[0] + values[1]),
                _ => values[0] + values[1] + values[2]
            };

            return true;
        }
    }
}
