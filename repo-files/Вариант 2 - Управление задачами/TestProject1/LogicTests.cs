using ClassLibrary1;
using Task = ClassLibrary1.TaskItem;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryAdd_TrimsTitle_AndSetsNewStatus()
        {
            TaskManagerService service = new TaskManagerService();

            bool ok = service.TryAdd("  Купить хлеб  ", "  ", out string error);

            Assert.True(ok);
            Assert.Equal(string.Empty, error);
            Assert.Single(service.Tasks);
            Assert.Equal("Купить хлеб", service.Tasks[0].Title);
            Assert.False(service.Tasks[0].IsCompleted);
        }

        [Fact]
        public void TryAdd_RejectsEmptyTitle()
        {
            TaskManagerService service = new TaskManagerService();

            Assert.False(service.TryAdd("   ", "Описание", out string error));
            Assert.NotEqual(string.Empty, error);
            Assert.Empty(service.Tasks);
        }

        [Fact]
        public void MarkCompleted_WithoutSelection_DoesNothing()
        {
            TaskManagerService service = new TaskManagerService();
            service.TryAdd("Задача", "", out _);

            Assert.False(service.MarkCompleted(null));
            Assert.False(service.Tasks[0].IsCompleted);
        }

        [Fact]
        public void MarkCompleted_SelectedTask_ChangesStatus()
        {
            TaskManagerService service = new TaskManagerService();
            service.TryAdd("Задача", "", out _);

            Assert.True(service.MarkCompleted(service.Tasks[0]));
            Assert.True(service.Tasks[0].IsCompleted);
            Assert.Contains("Выполнена", service.Tasks[0].Display);
        }

        [Fact]
        public void Delete_WithoutSelection_DoesNothing()
        {
            TaskManagerService service = new TaskManagerService();
            service.TryAdd("Задача", "", out _);

            Assert.False(service.Delete(null));
            Assert.Single(service.Tasks);
        }

        [Fact]
        public void Delete_SelectedTask_RemovesIt()
        {
            TaskManagerService service = new TaskManagerService();
            service.TryAdd("Первая", "", out _);
            service.TryAdd("Вторая", "", out _);

            Assert.True(service.Delete(service.Tasks[0]));
            Assert.Single(service.Tasks);
            Assert.Equal("Вторая", service.Tasks[0].Title);
        }

        [Fact]
        public void SaveAndLoad_ReturnsSameTasks()
        {
            string path = Path.Combine(Path.GetTempPath(), "tasks-test-" + Guid.NewGuid() + ".json");
            TaskManagerService service = new TaskManagerService();
            service.TryAdd("Задача", "Описание", out _);
            service.MarkCompleted(service.Tasks[0]);

            TaskManagerService.Save(path, service.Tasks);
            List<TaskItem> loaded = TaskManagerService.Load(path);

            Assert.Single(loaded);
            Assert.Equal("Задача", loaded[0].Title);
            Assert.True(loaded[0].IsCompleted);
            File.Delete(path);
        }

        [Fact]
        public void Load_MissingFile_ReturnsEmptyList()
        {
            string path = Path.Combine(Path.GetTempPath(), "no-tasks-" + Guid.NewGuid() + ".json");

            Assert.Empty(TaskManagerService.Load(path));
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryAdd_AllowsDuplicateTitles()
        {
            TaskManagerService service = new TaskManagerService();
            Assert.True(service.TryAdd("Задача", "Первая", out _));
            Assert.True(service.TryAdd("Задача", "Вторая", out _));
            Assert.Equal(2, service.Tasks.Count);
        }
}
}
