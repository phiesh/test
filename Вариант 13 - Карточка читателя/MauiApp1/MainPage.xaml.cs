using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly ReaderCardService _service = new ReaderCardService();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            IssueDatePicker.Date = DateTime.Today;
            IssueDatePicker.MaximumDate = DateTime.Today;
            TermEntry.Text = "14";
        }

        private void Refresh()
        {
            RecordsView.ItemsSource = null;
            RecordsView.ItemsSource = _service.Records.ToList();
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            bool desktop = DeviceInfo.Platform != DevicePlatform.Android;
            int? term = null;

            if (desktop)
            {
                if (!ReaderCardService.TryParseTerm(TermEntry.Text, out int days, out string termError))
                {
                    await DisplayAlert("Ошибка", termError, "ОК");
                    return;
                }

                term = days;
            }

            if (!_service.TryAdd(BookEntry.Text, ReaderEntry.Text, IssueDatePicker.Date, term, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            BookEntry.Text = string.Empty;
            ReaderEntry.Text = string.Empty;
            Refresh();
            DebugLogic.Write("Выдача добавлена");
        }

        private void OnClearClicked(object? sender, EventArgs e)
        {
            BookEntry.Text = string.Empty;
            ReaderEntry.Text = string.Empty;
            IssueDatePicker.Date = DateTime.Today;
            TermEntry.Text = "14";
            DebugLogic.Write("Форма очищена");
        }
    }
}
