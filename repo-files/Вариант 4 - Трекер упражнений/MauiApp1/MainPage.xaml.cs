using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly ExerciseTracker _tracker = new ExerciseTracker();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
        }

        private void Refresh()
        {
            ExercisesView.ItemsSource = null;
            ExercisesView.ItemsSource = _tracker.Exercises.ToList();
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            if (!_tracker.TryAdd(NameEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            NameEntry.Text = string.Empty;
            Refresh();
            DebugLogic.Write("Добавлено упражнение");
        }

        private void OnPlusClicked(object? sender, EventArgs e)
        {
            Exercise? item = ExercisesView.SelectedItem as Exercise;

            if (_tracker.Increase(item))
            {
                Refresh();
                DebugLogic.Write(item!.Display);
            }
        }

        private void OnMinusClicked(object? sender, EventArgs e)
        {
            Exercise? item = ExercisesView.SelectedItem as Exercise;

            if (_tracker.Decrease(item))
            {
                Refresh();
                DebugLogic.Write(item!.Display);
            }
        }

        private void OnResetClicked(object? sender, EventArgs e)
        {
            Exercise? item = ExercisesView.SelectedItem as Exercise;

            if (_tracker.Reset(item))
            {
                Refresh();
                DebugLogic.Write("Сброс: " + item!.Display);
            }
        }

        private void OnDeleteClicked(object? sender, EventArgs e)
        {
            Exercise? item = ExercisesView.SelectedItem as Exercise;

            if (_tracker.Remove(item))
            {
                Refresh();
                DebugLogic.Write("Упражнение удалено");
            }
        }
    }
}
