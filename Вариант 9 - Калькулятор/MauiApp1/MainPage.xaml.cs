using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();

            bool desktop = DeviceInfo.Platform != DevicePlatform.Android;
            OperationPicker.ItemsSource = desktop
                ? CalculatorLogic.DesktopOperations.ToList()
                : CalculatorLogic.MobileOperations.ToList();
            OperationPicker.SelectedIndex = 0;
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            string operation = OperationPicker.SelectedItem?.ToString() ?? string.Empty;

            if (!CalculatorLogic.TryCalculate(FirstEntry.Text, SecondEntry.Text, operation,
                    out decimal result, out string error))
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                DebugLogic.Write("Ошибка: " + error);
                return;
            }

            ResultLabel.Text = "Результат: " + result.ToString("0.######");
            ResultLabel.TextColor = Colors.Green;
            DebugLogic.Write("Операция " + operation + ", результат " + result);
        }

        private void OnResetClicked(object? sender, EventArgs e)
        {
            FirstEntry.Text = string.Empty;
            SecondEntry.Text = string.Empty;
            ResultLabel.Text = string.Empty;
            OperationPicker.SelectedIndex = 0;
            DebugLogic.Write("Сброс");
        }
    }
}
