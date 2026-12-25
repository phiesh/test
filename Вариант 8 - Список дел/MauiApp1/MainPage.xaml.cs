using ClassLibrary1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly TodoService _service = new TodoService();

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
        }

        private void Refresh()
        {
            TasksView.ItemsSource = null;
            TasksView.ItemsSource = _service.Items.ToList();
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            if (!_service.TryAdd(TaskEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            TaskEntry.Text = string.Empty;
            Refresh();
            DebugLogic.Write("Добавлена задача");
        }

        private void OnDeleteClicked(object? sender, EventArgs e)
        {
            TodoItem? item = TasksView.SelectedItem as TodoItem;

            if (_service.Remove(item))
            {
                Refresh();
                DebugLogic.Write("Задача удалена");
            }
        }

        private void OnDoneClicked(object? sender, EventArgs e)
        {
            TodoItem? item = TasksView.SelectedItem as TodoItem;

            if (_service.MarkDone(item))
            {
                Refresh();
                DebugLogic.Write("Задача выполнена");
            }
        }
    }
}
