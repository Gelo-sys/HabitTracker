namespace HabitTracker
{
    public class HabitLogic
    {
        public const int MaxHabits = 24;

        private readonly HabitRepository habitRepository = new HabitRepository();

        public HabitLogLogic Logs { get; } = new HabitLogLogic();

        public List<Habit> GetHabitsFor(string username)
        {
            return habitRepository.GetHabitsFor(username);
        }

        public HabitResult AddHabit(string username, string name, string mode, string color)
        {
            string trimmed = (name ?? "").Trim();

            if (trimmed.Length == 0)
            {
                return new HabitResult(false, "Enter a habit name.");
            }

            if (habitRepository.GetHabitsFor(username).Count >= MaxHabits)
            {
                return new HabitResult(false, $"You can have up to {MaxHabits} habits.");
            }

            if (habitRepository.Exists(username, trimmed))
            {
                return new HabitResult(false, "You already have a habit with that name.");
            }

            habitRepository.Add(new Habit
            {
                Username = username,
                Name = trimmed,
                Mode = mode,
                Color = color,
                CreatedAt = DateTime.Now
            });

            return new HabitResult(true, "Habit added.");
        }

        public HabitResult RenameHabit(string username, string oldName, string newName)
        {
            string trimmed = (newName ?? "").Trim();

            if (trimmed.Length == 0)
            {
                return new HabitResult(false, "Enter a habit name.");
            }

            if (trimmed == oldName)
            {
                return new HabitResult(true, "Name unchanged.");
            }

            bool caseOnlyChange = trimmed.Equals(oldName, StringComparison.OrdinalIgnoreCase);

            if (!caseOnlyChange && habitRepository.Exists(username, trimmed))
            {
                return new HabitResult(false, "You already have a habit with that name.");
            }

            habitRepository.Rename(username, oldName, trimmed);

            return new HabitResult(true, "Habit renamed.");
        }

        public HabitResult DeleteHabit(string username, string name)
        {
            if (!habitRepository.Remove(username, name))
            {
                return new HabitResult(false, "That habit could not be found.");
            }

            return new HabitResult(true, "Habit deleted.");
        }
    }
}
