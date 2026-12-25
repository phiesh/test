using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            UnitPicker.ItemsSource = new List<string> { "м", "см" };
            UnitPicker.SelectedIndex = 0;
        }

        private void OnUnitChanged(object? sender, EventArgs e)
        {
            HeightLabel.Text = UnitPicker.SelectedIndex == 1 ? "Рост (см)" : "Рост (м)";
            ResultLabel.Text = string.Empty;
            CategoryLabel.Text = string.Empty;
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            bool desktop = DeviceInfo.Platform != DevicePlatform.Android;
            bool centimeters = desktop && UnitPicker.SelectedIndex == 1;

            if (!BmiLogic.TryCalculate(MassEntry.Text, HeightEntry.Text, centimeters,
                    out double bmi, out string error))
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                CategoryLabel.Text = string.Empty;
                return;
            }

            ResultLabel.Text = $"ИМТ: {bmi:0.00}";
            ResultLabel.TextColor = Colors.Green;

            if (desktop)
            {
                CategoryLabel.Text = "Категория: " + BmiLogic.GetCategory(bmi);
            }

            DebugLogic.Write("ИМТ " + bmi.ToString("0.00"));
        }
    }
}
