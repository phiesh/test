using System.Text.Json;

namespace ClassLibrary1
{
    public class TaskItem
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public string Display
        {
            get
            {
                string status = IsCompleted ? "Выполнена" : "Не выполнена";
                string mark = IsCompleted ? "✓ " : string.Empty;
                string description = string.IsNullOrWhiteSpace(Description) ? string.Empty : " | " + Description;
                return mark + Title + " — " + status + description;
            }
        }
    }

    public class TaskManagerService
    {
        public List<TaskItem> Tasks { get; } = new List<TaskItem>();

        public bool TryAdd(string? title, string? description, out string error)
        {
            error = string.Empty;
            string cleanTitle = (title ?? string.Empty).Trim();

            if (cleanTitle.Length == 0)
            {
                error = "Введите заголовок задачи.";
                return false;
            }

            Tasks.Add(new TaskItem
            {
                Title = cleanTitle,
                Description = (description ?? string.Empty).Trim(),
                IsCompleted = false
            });

            return true;
        }

        public bool MarkCompleted(TaskItem? item)
        {
            if (item == null)
            {
                return false;
            }

            item.IsCompleted = true;
            return true;
        }

        public bool Delete(TaskItem? item)
        {
            return item != null && Tasks.Remove(item);
        }

        public static void Save(string path, List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks);
            File.WriteAllText(path, json);
        }

        public static List<TaskItem> Load(string path)
        {
            if (!File.Exists(path))
            {
                return new List<TaskItem>();
            }

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }
}
