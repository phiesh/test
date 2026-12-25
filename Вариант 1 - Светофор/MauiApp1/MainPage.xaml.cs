using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly ClassLibrary1.TrafficLight _light = new ClassLibrary1.TrafficLight();
        private IDispatcherTimer? _timer;
        private bool _autoMode;

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            UpdateLights();
        }

        private void UpdateLights()
        {
            RedLight.Color = _light.CurrentColor == LightColor.Red ? Colors.Red : Colors.LightGray;
            YellowLight.Color = _light.CurrentColor == LightColor.Yellow ? Colors.Gold : Colors.LightGray;
            GreenLight.Color = _light.CurrentColor == LightColor.Green ? Colors.Green : Colors.LightGray;
        }

        private void OnSwitchClicked(object? sender, EventArgs e)
        {
            if (_autoMode)
            {
                return;
            }

            LightColor color = _light.Next();
            DebugLogic.Write("Ручное переключение: " + color);
            UpdateLights();
        }

        private async void OnStartClicked(object? sender, EventArgs e)
        {
            if (_autoMode)
            {
                return;
            }

            if (!ClassLibrary1.TrafficLight.TryParseInterval(IntervalEntry.Text, out int seconds, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            _autoMode = true;
            SwitchButton.IsEnabled = false;
            StartButton.IsEnabled = false;

            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(seconds);
            _timer.Tick += OnTimerTick;
            _timer.Start();

            DebugLogic.Write("Автоматический режим запущен, интервал " + seconds + " с");
        }

        private void OnStopClicked(object? sender, EventArgs e)
        {
            StopTimer();
            DebugLogic.Write("Автоматический режим остановлен, цвет " + _light.CurrentColor);
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            _light.Next();
            UpdateLights();
            DebugLogic.Write("Таймер: цвет " + _light.CurrentColor);
        }

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= OnTimerTick;
                _timer = null;
            }

            _autoMode = false;
            SwitchButton.IsEnabled = true;
            StartButton.IsEnabled = true;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            StopTimer();
        }
    }
}
