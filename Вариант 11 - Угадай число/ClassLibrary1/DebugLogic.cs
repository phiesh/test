using System.Diagnostics;

namespace ClassLibrary1
{
    // Отладочный класс: показывает работу Debug на примере игры «Угадай число»
    public static class DebugLogic
    {
        public static void Test()
        {
            int secret = 42;
            string less = Logic.Hint(secret, 20);
            string more = Logic.Hint(secret, 60);
            bool win = Logic.IsWin(secret, 42);

            Debug.WriteLine("Подсказка: " + less + "; " + more);
            Debug.WriteLineIf(win == false, "Победа не достигнута");
            Debug.Assert(Logic.Hint(secret, secret).Contains("Победа"),
                "При совпадении должно быть сообщение о победе");
        }
    }
}
