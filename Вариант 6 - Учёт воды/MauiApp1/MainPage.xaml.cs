using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly WaterTrackerService _service = new WaterTrackerService();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            UpdateView();
        }

        private void UpdateView()
        {
            TotalLabel.Text = $"Выпито: {_service.TotalMl} мл";

            if (DeviceInfo.Platform != DevicePlatform.Android)
            {
                NormLabel.Text = $"Суточная норма: {_service.DailyNormMl} мл";
                PercentLabel.Text = $"Выполнено: {_service.Percent:0.#} %";
            }
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            if (!_service.TryAdd(VolumeEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            VolumeEntry.Text = string.Empty;
            UpdateView();
            DebugLogic.Write("Добавлено, всего " + _service.TotalMl + " мл");
        }

        private void OnQuickClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out int ml))
            {
                _service.Add(ml);
                UpdateView();
                DebugLogic.Write("Быстрая кнопка: " + ml + " мл");
            }
        }

        private async void OnSetNormClicked(object? sender, EventArgs e)
        {
            if (!_service.TrySetNorm(NormEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            UpdateView();
            DebugLogic.Write("Новая норма: " + _service.DailyNormMl + " мл");
        }
    }
}
