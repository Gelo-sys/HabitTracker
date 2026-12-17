namespace HabitTracker
{
    public class HabitLogic
    {
        public const int MaxHabits = 24;

        private readonly HabitJsonDataService habitService = new HabitJsonDataService();

        public HabitLogLogic Logs { get; } = new HabitLogLogic();

        public List<Habit> GetHabitsFor(string username)
        {
            return habitService.GetHabitsFor(username);
        }

        public HabitResult AddHabit(string username, string name, string mode, string color)
        {
            string trimmed = (name ?? "").Trim();

            if (trimmed.Length == 0)
            {
                return new HabitResult(false, "Enter a habit name.");
            }

            if (habitService.GetHabitsFor(username).Count >= MaxHabits)
            {
                return new HabitResult(false, $"You can have up to {MaxHabits} habits.");
            }

            if (habitService.Exists(username, trimmed))
            {
                return new HabitResult(false, "You already have a habit with that name.");
            }

            habitService.Add(new Habit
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

            if (!caseOnlyChange && habitService.Exists(username, trimmed))
            {
                return new HabitResult(false, "You already have a habit with that name.");
            }

            habitService.Rename(username, oldName, trimmed);
            Logs.RenameHabitLogs(username, oldName, trimmed);

            return new HabitResult(true, "Habit renamed.");
        }

        public HabitResult DeleteHabit(string username, string name)
        {
            if (!habitService.Remove(username, name))
            {
                return new HabitResult(false, "That habit could not be found.");
            }

            Logs.DeleteHabitLogs(username, name);

            return new HabitResult(true, "Habit deleted.");
        }
    }
}
