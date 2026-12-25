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

        private void OnOrderClicked(object? sender, EventArgs e)
        {
            bool checkPhone = DeviceInfo.Platform != DevicePlatform.Android;
            bool ok = TaxiLogic.TryCreateOrder(
                FromEntry.Text,
                ToEntry.Text,
                PhoneEntry.Text,
                checkPhone,
                out string error);

            if (ok)
            {
                ResultLabel.Text = "Заказ оформлен";
                ResultLabel.TextColor = Colors.Green;
                DebugLogic.Write("Заказ оформлен");
            }
            else
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                DebugLogic.Write("Ошибка заказа: " + error);
            }
        }
    }
}
