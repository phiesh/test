using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            bool withPrice = DeviceInfo.Platform != DevicePlatform.Android;

            if (!FuelLogic.TryCalculate(DistanceEntry.Text, FuelEntry.Text, PriceEntry.Text,
                    withPrice, out FuelResult? result, out string error))
            {
                ConsumptionLabel.Text = error;
                ConsumptionLabel.TextColor = Colors.Red;
                TripCostLabel.Text = string.Empty;
                CostPerKmLabel.Text = string.Empty;
                return;
            }

            ConsumptionLabel.Text = $"Расход: {result!.Consumption:0.00} л/100 км";
            ConsumptionLabel.TextColor = Colors.Green;

            if (withPrice)
            {
                TripCostLabel.Text = $"Стоимость поездки: {result.TripCost:0.00} ₽";
                CostPerKmLabel.Text = $"Стоимость 1 км: {result.CostPerKm:0.00} ₽";
            }

            DebugLogic.Write("Расход: " + result.Consumption.ToString("0.00"));
        }

        private void OnClearClicked(object? sender, EventArgs e)
        {
            DistanceEntry.Text = string.Empty;
            FuelEntry.Text = string.Empty;
            PriceEntry.Text = string.Empty;
            ConsumptionLabel.Text = string.Empty;
            TripCostLabel.Text = string.Empty;
            CostPerKmLabel.Text = string.Empty;
            DebugLogic.Write("Очищено");
        }
    }
}
