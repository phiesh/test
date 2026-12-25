using System.Diagnostics;

namespace ClassLibrary1
{
    // Отладочный класс: показывает работу Debug на примере перевода 2,5 кг в граммы
    public static class DebugLogic
    {
        public static void Test()
        {
            decimal result = Logic.Convert(2.5m, MassUnit.Kilogram, MassUnit.Gram);
            string text = Logic.Format(result, MassUnit.Gram);

            Debug.WriteLine("Результат: " + text);
            Debug.WriteLineIf(result > 0, "Перевод положительного значения выполнен");
            Debug.Assert(result == 2500m, "2,5 кг должно быть равно 2500 г");
        }
    }
}
