namespace ClassLibrary1
{
    public static class Logic
    {
        public const int DefaultMin = 1;
        public const int DefaultMax = 100;
        public const int MinLimit = -1000000;
        public const int MaxLimit = 1000000;

        // Границы: целые числа от -1000000 до 1000000, минимум меньше максимума
        public static bool TryRange(string minText, string maxText, out int min, out int max)
        {
            bool okMin = int.TryParse((minText ?? "").Trim(), out min);
            bool okMax = int.TryParse((maxText ?? "").Trim(), out max);
            if (okMin == false || okMax == false) return false;
            if (min < MinLimit || max > MaxLimit) return false;
            return min < max;
        }

        // Случайное число в диапазоне включительно
        public static int NewSecret(int min, int max)
        {
            return Random.Shared.Next(min, max + 1);
        }

        // Предположение: целое число в текущем диапазоне
        public static bool TryGuess(string text, int min, int max, out int guess)
        {
            if (int.TryParse((text ?? "").Trim(), out guess) == false) return false;
            return guess >= min && guess <= max;
        }

        public static string Hint(int secret, int guess)
        {
            if (guess < secret) return "Загаданное число больше";
            if (guess > secret) return "Загаданное число меньше";
            return "Победа! Загаданное число: " + secret;
        }

        public static bool IsWin(int secret, int guess)
        {
            return secret == guess;
        }
    }
}
