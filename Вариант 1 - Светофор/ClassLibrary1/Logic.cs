namespace ClassLibrary1
{
    public enum LightColor
    {
        Red,
        Yellow,
        Green
    }

    public class TrafficLight
    {
        public LightColor CurrentColor { get; private set; } = LightColor.Red;

        public LightColor Next()
        {
            CurrentColor = CurrentColor switch
            {
                LightColor.Red => LightColor.Yellow,
                LightColor.Yellow => LightColor.Green,
                _ => LightColor.Red
            };

            return CurrentColor;
        }

        public static bool TryParseInterval(string? text, out int seconds, out string error)
        {
            error = string.Empty;
            seconds = 0;

            if (!int.TryParse(text?.Trim(), out seconds) || seconds < 1 || seconds > 60)
            {
                error = "Интервал должен быть целым числом от 1 до 60 секунд.";
                return false;
            }

            return true;
        }
    }
}
