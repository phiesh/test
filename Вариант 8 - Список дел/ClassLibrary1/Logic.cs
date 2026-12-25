namespace ClassLibrary1
{
    public class TodoItem
    {
        public string Text { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public string Display
        {
            get
            {
                string status = IsCompleted ? "выполнена" : "не выполнена";
                string mark = IsCompleted ? "✓ " : string.Empty;
                return mark + Text + " — " + status;
            }
        }
    }

    public class TodoService
    {
        public List<TodoItem> Items { get; } = new List<TodoItem>();

        public bool TryAdd(string? text, out string error)
        {
            error = string.Empty;
            string clean = (text ?? string.Empty).Trim();

            if (clean.Length < 1 || clean.Length > 100)
            {
                error = "Текст задачи должен содержать от 1 до 100 символов.";
                return false;
            }

            Items.Add(new TodoItem { Text = clean, IsCompleted = false });
            return true;
        }

        public bool Remove(TodoItem? item)
        {
            return item != null && Items.Remove(item);
        }

        public bool MarkDone(TodoItem? item)
        {
            if (item == null)
            {
                return false;
            }

            item.IsCompleted = true;
            return true;
        }
    }
}
