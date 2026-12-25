using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        bool desktop;
        int min;
        int max;
        int secret;
        int attempts;
        bool won;

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            desktop = DeviceInfo.Platform == DevicePlatform.WinUI;
            DesktopBlock.IsVisible = desktop;
            MinEntry.Text = Logic.DefaultMin.ToString();
            MaxEntry.Text = Logic.DefaultMax.ToString();
            StartNewGame(Logic.DefaultMin, Logic.DefaultMax);
        }

        void StartNewGame(int newMin, int newMax)
        {
            min = newMin;
            max = newMax;
            secret = Logic.NewSecret(min, max);
            attempts = 0;
            won = false;
            RangeLabel.Text = "Диапазон: от " + min + " до " + max;
            AttemptsLabel.Text = "Количество попыток: 0";
            HintLabel.Text = "";
            ErrorLabel.Text = "";
            GuessEntry.Text = "";
            CheckButton.IsEnabled = true;
        }

        void OnCheckClicked(object sender, EventArgs e)
        {
            if (won == true)
            {
                return;
            }

            if (Logic.TryGuess(GuessEntry.Text, min, max, out int guess) == false)
            {
                ErrorLabel.Text = "Введите целое число от " + min + " до " + max;
                return;
            }

            ErrorLabel.Text = "";
            attempts = attempts + 1;
            string hint = Logic.Hint(secret, guess);

            if (Logic.IsWin(secret, guess) == true)
            {
                won = true;
                CheckButton.IsEnabled = false;
                if (desktop == true)
                {
                    hint = hint + ". Попыток: " + attempts;
                }
            }

            HintLabel.Text = hint;
            if (desktop == true)
            {
                AttemptsLabel.Text = "Количество попыток: " + attempts;
            }
        }

        void OnNewGameClicked(object sender, EventArgs e)
        {
            int newMin = Logic.DefaultMin;
            int newMax = Logic.DefaultMax;

            if (desktop == true)
            {
                if (Logic.TryRange(MinEntry.Text, MaxEntry.Text, out int valueMin, out int valueMax) == false)
                {
                    ErrorLabel.Text = "Границы: целые числа от -1000000 до 1000000, минимум меньше максимума";
                    return;
                }

                newMin = valueMin;
                newMax = valueMax;
            }

            StartNewGame(newMin, newMax);
        }
    }
}
