using System.Diagnostics;

namespace ClassLibrary1
{
    public static class DebugLogic
    {
        public static string LastMessage { get; private set; } = string.Empty;

        public static void Write(string message)
        {
            LastMessage = message;
            Debug.WriteLine("[Температура] " + message);
        }
    
        public static void Test()
        {
            Write("Проверка отладки");
            Debug.WriteLineIf(string.IsNullOrEmpty(LastMessage), "Сообщение отладки не записано");
            Debug.Assert(!string.IsNullOrEmpty(LastMessage), "Класс отладки должен сохранять сообщение");
        }
}
}
