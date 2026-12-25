using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryAdd_ValidText_TrimmedAndNotCompleted()
        {
            TodoService service = new TodoService();

            Assert.True(service.TryAdd("  Сделать отчёт  ", out _));
            Assert.Equal("Сделать отчёт", service.Items[0].Text);
            Assert.False(service.Items[0].IsCompleted);
        }

        [Fact]
        public void TryAdd_RejectsEmptyAndTooLongText()
        {
            TodoService service = new TodoService();

            Assert.False(service.TryAdd("   ", out _));
            Assert.False(service.TryAdd(new string('а', 101), out _));
            Assert.True(service.TryAdd(new string('а', 100), out _));
            Assert.Single(service.Items);
        }

        [Fact]
        public void DuplicateTexts_AreAllowed()
        {
            TodoService service = new TodoService();

            Assert.True(service.TryAdd("Задача", out _));
            Assert.True(service.TryAdd("Задача", out _));
            Assert.Equal(2, service.Items.Count);
        }

        [Fact]
        public void Remove_WithoutSelection_DoesNothing()
        {
            TodoService service = new TodoService();
            service.TryAdd("Задача", out _);

            Assert.False(service.Remove(null));
            Assert.Single(service.Items);
        }

        [Fact]
        public void MarkDone_ChangesDisplay()
        {
            TodoService service = new TodoService();
            service.TryAdd("Задача", out _);

            Assert.False(service.MarkDone(null));
            Assert.True(service.MarkDone(service.Items[0]));
            Assert.True(service.Items[0].IsCompleted);
            Assert.Contains("выполнена", service.Items[0].Display);
            Assert.StartsWith("✓", service.Items[0].Display);
        }

        [Fact]
        public void Remove_SelectedTask()
        {
            TodoService service = new TodoService();
            service.TryAdd("Задача", out _);

            Assert.True(service.Remove(service.Items[0]));
            Assert.Empty(service.Items);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryAdd_TrimsSpaces()
        {
            TodoService service = new TodoService();
            Assert.True(service.TryAdd("  Задача  ", out _));
            Assert.Equal("Задача", service.Items[0].Text);
        }

        [Fact]
        public void Remove_Null_ReturnsFalse()
        {
            Assert.False(new TodoService().Remove(null));
        }

        [Fact]
        public void MarkDone_Null_ReturnsFalse()
        {
            Assert.False(new TodoService().MarkDone(null));
        }
}
}
