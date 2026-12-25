namespace ClassLibrary1
{
    public class Exercise
    {
        public string Name { get; set; } = string.Empty;

        public int Count { get; set; }

        public string Display => $"{Name}: {Count}";
    }

    public class ExerciseTracker
    {
        public List<Exercise> Exercises { get; } = new List<Exercise>();

        public bool TryAdd(string? name, out string error)
        {
            error = string.Empty;
            string clean = (name ?? string.Empty).Trim();

            if (clean.Length == 0)
            {
                error = "Введите название упражнения.";
                return false;
            }

            if (Exercises.Any(e => string.Equals(e.Name, clean, StringComparison.OrdinalIgnoreCase)))
            {
                error = "Упражнение с таким названием уже есть.";
                return false;
            }

            Exercises.Add(new Exercise { Name = clean, Count = 0 });
            return true;
        }

        public bool Increase(Exercise? exercise)
        {
            if (exercise == null)
            {
                return false;
            }

            exercise.Count++;
            return true;
        }

        public bool Decrease(Exercise? exercise)
        {
            if (exercise == null || exercise.Count == 0)
            {
                return false;
            }

            exercise.Count--;
            return true;
        }

        public bool Reset(Exercise? exercise)
        {
            if (exercise == null)
            {
                return false;
            }

            exercise.Count = 0;
            return true;
        }

        public bool Remove(Exercise? exercise)
        {
            return exercise != null && Exercises.Remove(exercise);
        }
    }
}
