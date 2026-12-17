namespace HabitTracker
{
    public class HabitLogLogic
    {
        public const int MaxNoteLength = 500;

        private readonly HabitLogJsonDataService logService = new HabitLogJsonDataService();

        public bool IsLoggedOn(string username, string habitName, DateOnly date)
        {
            return logService.Find(username, habitName, date) != null;
        }

        public string? GetNote(string username, string habitName, DateOnly date)
        {
            return logService.Find(username, habitName, date)?.Note;
        }

        public int CountLogs(string username, string habitName)
        {
            return logService.GetLogsFor(username, habitName).Count;
        }

        public List<HabitLog> GetAllLogs(string username)
        {
            return logService.GetAllFor(username);
        }

        public int GetStreak(string username, string habitName, DateOnly today)
        {
            var loggedDays = new HashSet<DateOnly>(
                logService.GetLogsFor(username, habitName).Select(l => l.Date));

            DateOnly cursor = loggedDays.Contains(today) ? today : today.AddDays(-1);
            int streak = 0;

            while (loggedDays.Contains(cursor))
            {
                streak++;
                cursor = cursor.AddDays(-1);
            }

            return streak;
        }

        public void SaveLog(string username, string habitName, DateOnly date, string? note)
        {
            string? cleaned = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

            if (cleaned != null && cleaned.Length > MaxNoteLength)
            {
                cleaned = cleaned.Substring(0, MaxNoteLength);
            }

            logService.Upsert(new HabitLog
            {
                Username = username,
                HabitName = habitName,
                Date = date,
                Note = cleaned,
                LoggedAt = DateTime.Now
            });
        }

        public bool RemoveLog(string username, string habitName, DateOnly date)
        {
            return logService.Remove(username, habitName, date);
        }

        public void RenameHabitLogs(string username, string oldName, string newName)
        {
            logService.RenameHabit(username, oldName, newName);
        }

        public void DeleteHabitLogs(string username, string habitName)
        {
            logService.RemoveAllFor(username, habitName);
        }
    }
}
