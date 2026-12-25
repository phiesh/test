using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly bool _isDesktop;
        private bool _ready;

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
            _isDesktop = DeviceInfo.Platform != DevicePlatform.Android;

            if (_isDesktop)
            {
                CategoryPicker.ItemsSource = new List<string> { "Масса", "Расстояние" };
                CategoryPicker.SelectedIndex = 0;
            }

            LoadUnits(0);
            _ready = true;
        }

        private void LoadUnits(int categoryIndex)
        {
            List<UnitOption> units = categoryIndex == 0
                ? ConverterLogic.MassUnits.ToList()
                : ConverterLogic.DistanceUnits.ToList();

            FromPicker.ItemsSource = units;
            ToPicker.ItemsSource = units;

            if (categoryIndex == 0)
            {
                FromPicker.SelectedIndex = 2;
                ToPicker.SelectedIndex = 1;
            }
            else
            {
                FromPicker.SelectedIndex = 4;
                ToPicker.SelectedIndex = 3;
            }

            ResultLabel.Text = string.Empty;
        }

        private void OnCategoryChanged(object? sender, EventArgs e)
        {
            if (!_ready)
            {
                return;
            }

            LoadUnits(Math.Max(CategoryPicker.SelectedIndex, 0));
        }

        private void OnUnitChanged(object? sender, EventArgs e)
        {
            if (_ready && !_isDesktop)
            {
                Calculate();
            }
        }

        private void OnValueChanged(object? sender, TextChangedEventArgs e)
        {
            if (_ready && !_isDesktop)
            {
                Calculate();
            }
        }

        private void OnConvertClicked(object? sender, EventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            if (FromPicker.SelectedItem is not UnitOption from || ToPicker.SelectedItem is not UnitOption to)
            {
                return;
            }

            if (!_isDesktop && string.IsNullOrWhiteSpace(ValueEntry.Text))
            {
                ResultLabel.Text = string.Empty;
                return;
            }

            if (!ConverterLogic.TryParseNonNegative(ValueEntry.Text, out decimal value, out string error))
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            decimal result = ConverterLogic.Convert(value, from, to);
            ResultLabel.Text = $"{result:0.######} {to.Name}";
            ResultLabel.TextColor = Colors.Green;
            DebugLogic.Write($"{from.Name} → {to.Name}: {result:0.######}");
        }
    }
}
