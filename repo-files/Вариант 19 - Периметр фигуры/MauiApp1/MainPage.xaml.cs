using System.Globalization;
using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly Label[] _labels;
        private readonly Entry[] _entries;

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();

            _labels = new[] { Param1Label, Param2Label, Param3Label };
            _entries = new[] { Param1Entry, Param2Entry, Param3Entry };

            FigurePicker.ItemsSource = PerimeterLogic.Names;
            FigurePicker.SelectedIndex = 0;
            UpdateFigure();
        }

        private FigureType CurrentFigure => (FigureType)Math.Max(FigurePicker.SelectedIndex, 0);

        private void OnFigureChanged(object? sender, EventArgs e)
        {
            UpdateFigure();
        }

        private void UpdateFigure()
        {
            FigureType figure = CurrentFigure;
            string[] labels = PerimeterLogic.GetLabels(figure);

            for (int i = 0; i < 3; i++)
            {
                bool visible = i < labels.Length;
                _labels[i].IsVisible = visible;
                _entries[i].IsVisible = visible;
                _entries[i].Text = string.Empty;

                if (visible)
                {
                    _labels[i].Text = labels[i];
                }
            }

            ResultLabel.Text = string.Empty;
            FormulaLabel.Text = PerimeterLogic.GetFormula(figure);
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            FigureType figure = CurrentFigure;
            int need = PerimeterLogic.GetLabels(figure).Length;
            double[] values = new double[need];

            for (int i = 0; i < need; i++)
            {
                string text = _entries[i].Text?.Trim().Replace(',', '.') ?? string.Empty;

                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
                {
                    ResultLabel.Text = "Введите положительные числа во все поля.";
                    ResultLabel.TextColor = Colors.Red;
                    return;
                }
            }

            if (!PerimeterLogic.TryCalculate(figure, values, out double perimeter, out string error))
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            ResultLabel.Text = $"Периметр: {perimeter:0.##} ед.";
            ResultLabel.TextColor = Colors.Green;
            DebugLogic.Write("Периметр: " + perimeter.ToString("0.##"));
        }
    }
}
