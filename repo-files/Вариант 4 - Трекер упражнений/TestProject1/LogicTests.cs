using ClassLibrary1;

namespace TestProject1
{
    public class LogicTests
    {
        [Fact]
        public void TryAdd_AddsWithZeroCounter()
        {
            ExerciseTracker tracker = new ExerciseTracker();

            Assert.True(tracker.TryAdd("  Приседания ", out _));
            Assert.Single(tracker.Exercises);
            Assert.Equal("Приседания", tracker.Exercises[0].Name);
            Assert.Equal(0, tracker.Exercises[0].Count);
        }

        [Fact]
        public void TryAdd_RejectsEmptyAndDuplicateNames()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            tracker.TryAdd("Приседания", out _);

            Assert.False(tracker.TryAdd("   ", out string emptyError));
            Assert.NotEqual(string.Empty, emptyError);
            Assert.False(tracker.TryAdd("приседания", out string duplicateError));
            Assert.NotEqual(string.Empty, duplicateError);
            Assert.Single(tracker.Exercises);
        }

        [Fact]
        public void IncreaseAndDecrease_ChangeCounter()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            tracker.TryAdd("Приседания", out _);
            Exercise exercise = tracker.Exercises[0];

            Assert.True(tracker.Increase(exercise));
            Assert.Equal(1, exercise.Count);
            Assert.True(tracker.Decrease(exercise));
            Assert.Equal(0, exercise.Count);
        }

        [Fact]
        public void Decrease_AtZero_DoesNothing()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            tracker.TryAdd("Приседания", out _);

            Assert.False(tracker.Decrease(tracker.Exercises[0]));
            Assert.Equal(0, tracker.Exercises[0].Count);
        }

        [Fact]
        public void Actions_WithoutSelection_DoNothing()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            tracker.TryAdd("Приседания", out _);

            Assert.False(tracker.Increase(null));
            Assert.False(tracker.Decrease(null));
            Assert.False(tracker.Reset(null));
            Assert.False(tracker.Remove(null));
            Assert.Single(tracker.Exercises);
        }

        [Fact]
        public void ResetAndRemove_SelectedExercise()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            tracker.TryAdd("Приседания", out _);
            Exercise exercise = tracker.Exercises[0];
            tracker.Increase(exercise);
            tracker.Increase(exercise);

            Assert.True(tracker.Reset(exercise));
            Assert.Equal(0, exercise.Count);
            Assert.True(tracker.Remove(exercise));
            Assert.Empty(tracker.Exercises);
        }

        [Fact]
        public void DebugLogic_StoresLastMessage()
        {
            DebugLogic.Write("Проверка");
            Assert.Contains("Проверка", DebugLogic.LastMessage);
        }
    
        [Fact]
        public void TryAdd_TrimsName()
        {
            ExerciseTracker tracker = new ExerciseTracker();
            Assert.True(tracker.TryAdd("  Бег  ", out _));
            Assert.Equal("Бег", tracker.Exercises[0].Name);
        }

        [Fact]
        public void Increase_Null_ReturnsFalse()
        {
            Assert.False(new ExerciseTracker().Increase(null));
        }

        [Fact]
        public void Decrease_Null_ReturnsFalse()
        {
            Assert.False(new ExerciseTracker().Decrease(null));
        }
}
}
