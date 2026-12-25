using ClassLibrary1;
using Task = ClassLibrary1.TaskItem;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private readonly TaskManagerService _service = new TaskManagerService();
        private readonly string _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "tasks.json");

        public MainPage()
        {
            InitializeComponent();
            DebugLogic.Test();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                _service.Tasks.Clear();
                _service.Tasks.AddRange(TaskManagerService.Load(_filePath));
                RefreshList();
                DebugLogic.Write("Загружено задач: " + _service.Tasks.Count);
            }
            catch (Exception ex)
            {
                _ = DisplayAlert("Ошибка", "Не удалось загрузить задачи: " + ex.Message, "ОК");
            }
        }

        private void RefreshList()
        {
            TasksView.ItemsSource = null;
            TasksView.ItemsSource = _service.Tasks.ToList();
        }

        private async void SaveWithMessage()
        {
            try
            {
                TaskManagerService.Save(_filePath, _service.Tasks);
                DebugLogic.Write("Сохранено задач: " + _service.Tasks.Count);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", "Не удалось сохранить задачи: " + ex.Message, "ОК");
            }
        }

        private async void OnAddClicked(object? sender, EventArgs e)
        {
            if (!_service.TryAdd(TitleEntry.Text, DescriptionEntry.Text, out string error))
            {
                await DisplayAlert("Ошибка", error, "ОК");
                return;
            }

            TitleEntry.Text = string.Empty;
            DescriptionEntry.Text = string.Empty;
            RefreshList();
            SaveWithMessage();
        }

        private async void OnDoneClicked(object? sender, EventArgs e)
        {
            Task? item = TasksView.SelectedItem as Task;

            if (item == null)
            {
                return;
            }

            _service.MarkCompleted(item);
            RefreshList();
            SaveWithMessage();
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            Task? item = TasksView.SelectedItem as Task;

            if (item == null)
            {
                return;
            }

            _service.Delete(item);
            RefreshList();
            SaveWithMessage();
        }
    }
}
