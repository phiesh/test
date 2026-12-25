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

            _labels = new[] { Param1Label, Param2Label, Param3Label, Param4Label };
            _entries = new[] { Param1Entry, Param2Entry, Param3Entry, Param4Entry };

            FigurePicker.ItemsSource = AreaLogic.Names;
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
            string[] labels = AreaLogic.GetLabels(figure);

            for (int i = 0; i < 4; i++)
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
            FormulaLabel.Text = AreaLogic.GetFormula(figure);
        }

        private void OnCalculateClicked(object? sender, EventArgs e)
        {
            FigureType figure = CurrentFigure;
            int need = AreaLogic.GetLabels(figure).Length;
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

            if (!AreaLogic.TryCalculate(figure, values, out double area, out string error))
            {
                ResultLabel.Text = error;
                ResultLabel.TextColor = Colors.Red;
                return;
            }

            ResultLabel.Text = $"Площадь: {area:0.##} кв. ед.";
            ResultLabel.TextColor = Colors.Green;
            DebugLogic.Write("Площадь: " + area.ToString("0.##"));
        }
    }
}
