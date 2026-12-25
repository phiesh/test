using ClassLibrary1;

namespace MauiApp1
{
    public class DenominationOption
    {
        public decimal Value { get; set; }

        public string Title { get; set; } = string.Empty;

        public bool Selected { get; set; }
    }

    public partial class MainPage : ContentPage
    {
        private readonly List<DenominationOption> _denominations = CashExchangeLogic.Allowed
            .Select(value => new DenominationOption { Value = value, Title = value.ToString("0") })
            .ToList();

        private readonly List<string> _history = new List<string>();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            BindingContext = this;
        }

        public List<DenominationOption> Denominations => _denominations;

        private void OnDenominationChanged(object? sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox box && box.BindingContext is DenominationOption option)
            {
                option.Selected = e.Value;
            }
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            List<decimal> selected = _denominations.Where(d => d.Selected).Select(d => d.Value).ToList();

            if (!CashExchangeLogic.TryCalculate(AmountEntry.Text, selected, out ExchangeResult? result, out string error))
            {
                ResultEditor.Text = error;
                RemainderLabel.Text = string.Empty;
                return;
            }

            string text = CashExchangeLogic.FormatResult(result!);
            ResultEditor.Text = text;
            RemainderLabel.Text = $"Остаток: {result!.Remainder:0.##} ₽";

            if (DeviceInfo.Platform != DevicePlatform.Android)
            {
                _history.Insert(0, $"{DateTime.Now:HH:mm:ss} | {result.OriginalAmount:0.##} ₽ | остаток {result.Remainder:0.##} ₽");
                HistoryView.ItemsSource = null;
                HistoryView.ItemsSource = _history.ToList();
            }

            DebugLogic.Write("Расчёт: " + result.OriginalAmount + " ₽, остаток " + result.Remainder);
        }
    }
}
