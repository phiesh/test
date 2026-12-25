using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        bool desktop;
        List<string> names = new List<string>();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            desktop = DeviceInfo.Platform == DevicePlatform.WinUI;

            for (int i = 0; i < Logic.Units.Length; i++)
            {
                names.Add(Logic.Name(Logic.Units[i]));
            }

            FromPicker.ItemsSource = names;
            ToPicker.ItemsSource = names;
            DesktopBlock.IsVisible = desktop;
            ResetButton.IsVisible = desktop;
            MobileDirectionLabel.IsVisible = desktop == false;
            ResetFields();
        }

        void ResetFields()
        {
            ValueEntry.Text = "";
            ResultLabel.Text = "";
            ErrorLabel.Text = "";
            FromPicker.SelectedIndex = 1;
            ToPicker.SelectedIndex = 0;
        }

        void OnConvertClicked(object sender, EventArgs e)
        {
            if (Logic.TryValue(ValueEntry.Text, out decimal value) == false)
            {
                ErrorLabel.Text = "Введите неотрицательное число";
                ResultLabel.Text = "";
                return;
            }

            MassUnit from = Logic.DefaultFrom;
            MassUnit to = Logic.DefaultTo;

            if (desktop == true)
            {
                from = Logic.Units[FromPicker.SelectedIndex];
                to = Logic.Units[ToPicker.SelectedIndex];
            }

            decimal result = Logic.Convert(value, from, to);
            ErrorLabel.Text = "";
            ResultLabel.Text = Logic.Format(result, to);
        }

        void OnResetClicked(object sender, EventArgs e)
        {
            ResetFields();
        }
    }
}
