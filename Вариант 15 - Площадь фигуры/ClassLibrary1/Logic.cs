namespace ClassLibrary1
{
    public enum FigureType
    {
        Rectangle,
        Triangle,
        Parallelogram,
        Trapezoid,
        Rhombus
    }

    public static class AreaLogic
    {
        public static string[] Names => new[]
        {
            "Прямоугольник", "Треугольник", "Параллелограмм", "Трапеция", "Ромб"
        };

        public static string[] GetLabels(FigureType figure)
        {
            return figure switch
            {
                FigureType.Rectangle => new[] { "a", "b" },
                FigureType.Triangle => new[] { "a (основание)", "h (высота)" },
                FigureType.Parallelogram => new[] { "a", "h" },
                FigureType.Trapezoid => new[] { "a", "b", "h" },
                _ => new[] { "d1", "d2" }
            };
        }

        public static string GetFormula(FigureType figure)
        {
            return figure switch
            {
                FigureType.Rectangle => "S = a × b",
                FigureType.Triangle => "S = a × h / 2",
                FigureType.Parallelogram => "S = a × h",
                FigureType.Trapezoid => "S = (a + b) × h / 2",
                _ => "S = d1 × d2 / 2"
            };
        }

        public static bool TryCalculate(FigureType figure, double[] values, out double area, out string error)
        {
            area = 0;
            error = string.Empty;
            int need = GetLabels(figure).Length;

            if (values == null || values.Length < need)
            {
                error = "Заполните все параметры фигуры.";
                return false;
            }

            for (int i = 0; i < need; i++)
            {
                if (double.IsNaN(values[i]) || double.IsInfinity(values[i]) || values[i] <= 0)
                {
                    error = "Все длины должны быть положительными числами.";
                    return false;
                }
            }

            area = figure switch
            {
                FigureType.Rectangle => values[0] * values[1],
                FigureType.Triangle => values[0] * values[1] / 2,
                FigureType.Parallelogram => values[0] * values[1],
                FigureType.Trapezoid => (values[0] + values[1]) * values[2] / 2,
                _ => values[0] * values[1] / 2
            };

            return true;
        }
    }
}
