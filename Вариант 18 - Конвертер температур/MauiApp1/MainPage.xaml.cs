using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly bool _isDesktop;
        private readonly List<string> _history = new List<string>();
        private bool _ready;

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            _isDesktop = DeviceInfo.Platform != DevicePlatform.Android;

            DirectionPicker.ItemsSource = new List<string> { "°C → °F", "°F → °C" };
            DirectionPicker.SelectedIndex = 0;
            _ready = true;
        }

        private void OnInputChanged(object? sender, TextChangedEventArgs e)
        {
            if (_ready && !_isDesktop)
            {
                Calculate(addToHistory: false);
            }
        }

        private void OnDirectionChanged(object? sender, EventArgs e)
        {
            if (_ready && !_isDesktop)
            {
                Calculate(addToHistory: false);
            }
            else
            {
                ResultLabel.Text = string.Empty;
            }
        }

        private void OnConvertClicked(object? sender, EventArgs e)
        {
            Calculate(addToHistory: true);
        }

        private void Calculate(bool addToHistory)
        {
            if (!_isDesktop && string.IsNullOrWhiteSpace(TemperatureEntry.Text))
            {
                ResultLabel.Text = string.Empty;
                return;
            }

            if (!TemperatureLogic.TryParse(TemperatureEntry.Text, out double value))
            {
                ResultLabel.Text = "Введите число.";
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            bool celsiusToFahrenheit = DirectionPicker.SelectedIndex == 0;
            double result = TemperatureLogic.Convert(value, celsiusToFahrenheit);
            string targetSymbol = TemperatureLogic.GetSymbol(celsiusToFahrenheit);

            ResultLabel.Text = $"{result:0.00} {targetSymbol}";
            ResultLabel.TextColor = Colors.Green;

            if (_isDesktop && addToHistory)
            {
                string sourceSymbol = celsiusToFahrenheit ? "°C" : "°F";
                _history.Insert(0, $"{value:0.##} {sourceSymbol} → {result:0.00} {targetSymbol}");
                HistoryLabel.Text = "История:\n" + string.Join("\n", _history);
            }

            DebugLogic.Write("Результат: " + ResultLabel.Text);
        }
    }
}
