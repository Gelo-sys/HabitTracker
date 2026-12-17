using System.Drawing.Drawing2D;
using System.Drawing.Text;
using HabitTracker;

namespace HabitTrackerWinForms;

public partial class MainForm : ThemedForm
{
    private const int ReminderHour = 20;

    private sealed record HabitItem(string Name, HabitMode Mode, string Color);

    private readonly string _username;
    private readonly HabitLogic _habits = new();
    private readonly HabitLogLogic _logs;
    private readonly Control[] _pages;
    private readonly Button[] _tabs;
    private readonly string[] _titles = { "Your habits", "Logs", "Stats" };
    private readonly HabitListPanel _historyPanel = new() { Dock = DockStyle.Fill };
    private readonly HabitListPanel _journalPanel = new() { Dock = DockStyle.Fill };
    private readonly MonthCalendar _calendar = new()
    {
        Dock = DockStyle.None,
        MaxSelectionCount = 1
    };
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 60_000 };
    private DateOnly _shownDay = Today();

    public bool LoggedOut { get; private set; }

    public MainForm(string username)
    {
        InitializeComponent();
        _username = username;
        _logs = _habits.Logs;
        lblUser.Text = "@" + username;
        lblDate.Text = DateTime.Today.ToString("dddd, MMMM d");
        _pages = new Control[] { pnlPageHabits, pnlPageLogs, pnlPageStats };
        _tabs = new[] { btnTabHabits, btnTabLogs, btnTabStats };

        lblLogsInfo.Visible = false;
        lblStatsInfo.Visible = false;

        var logsHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 16, 24, 16) };
        logsHost.Controls.Add(_historyPanel);
        pnlPageLogs.Controls.Add(logsHost);

        var calendarHost = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 16),
            Tag = "surface"
        };
        calendarHost.Controls.Add(_calendar);
        calendarHost.Layout += (_, _) => CenterCalendar(calendarHost);

        var statsHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 16, 24, 16) };
        statsHost.Controls.Add(_journalPanel);
        statsHost.Controls.Add(calendarHost);
        pnlPageStats.Controls.Add(statsHost);

        lblBanner.Padding = new Padding(16, 0, 16, 0);

        _calendar.DateSelected += (_, e) => ShowJournal(e.Start);
        Theme.Changed += OnThemeChanged;

        _clock.Tick += (_, _) => OnClockTick();
        _clock.Start();

        RefreshAll();
        ShowPage(0);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _clock.Stop();
        _clock.Dispose();
        Theme.Changed -= OnThemeChanged;
        base.OnFormClosed(e);
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.Today);

    private void Tab_Click(object? sender, EventArgs e) => ShowPage(Array.IndexOf(_tabs, sender));

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        LoggedOut = true;
        Close();
    }

    private void btnAddHabit_Click(object? sender, EventArgs e)
    {
        string color = HabitColors.NextUnused(_habits.GetHabitsFor(_username).Select(h => h.Color));

        using var dialog = new AddHabitForm(HabitColors.ToColor(color));
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        string mode = dialog.Mode == HabitMode.Stop ? HabitModes.Stop : HabitModes.Keep;
        HabitResult result = _habits.AddHabit(_username, dialog.HabitName, mode, color);

        if (!result.Success)
        {
            ShowInfo(result.Message);
            return;
        }

        RefreshAll();
    }

    private void RenameHabit(string currentName)
    {
        using var dialog = new RenameHabitForm(currentName);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        HabitResult result = _habits.RenameHabit(_username, currentName, dialog.NewName);

        if (!result.Success)
        {
            ShowInfo(result.Message);
            return;
        }

        RefreshAll();
    }

    private void DeleteHabit(string name)
    {
        DialogResult answer = MessageBox.Show(this,
            $"Delete \"{name}\" and all of its logs and notes? This can't be undone.",
            "Delete habit",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes) return;

        _habits.DeleteHabit(_username, name);
        RefreshAll();
    }

    private void ShowInfo(string message)
    {
        MessageBox.Show(this, message, "Habit Tracker", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void flowHabits_ClientSizeChanged(object? sender, EventArgs e) => flowHabits.PerformLayout();

    private void flowLegend_ClientSizeChanged(object? sender, EventArgs e) => ResizeRows(flowLegend);

    private static void ResizeRows(FlowLayoutPanel flow)
    {
        int width = flow.ClientSize.Width - flow.Padding.Horizontal;
        foreach (Control row in flow.Controls)
        {
            row.Width = width - row.Margin.Horizontal;
        }
    }

    private void ShowPage(int index)
    {
        for (int i = 0; i < _pages.Length; i++)
        {
            _pages[i].Visible = i == index;
            _tabs[i].Tag = i == index ? "nav-active" : null;
        }
        lblTitle.Text = _titles[index];
        btnAddHabit.Visible = index == 0;
        Theme.Apply(pnlTabs);
    }

    private static HabitMode ParseMode(string mode) => mode == HabitModes.Stop ? HabitMode.Stop : HabitMode.Keep;

    private static string StreakText(HabitItem h, int streak) => h.Mode == HabitMode.Keep
        ? $"\U0001F525 {streak} day streak"
        : $"\U0001F525 {streak} {(streak == 1 ? "day" : "days")} stayed clean";

    private static string Subtitle(HabitItem h) => h.Mode == HabitMode.Keep
        ? "Keeping this habit"
        : "Stopping this habit";

    private static string Flatten(string text) => text.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');

    private static void Clear(Control host)
    {
        foreach (Control c in host.Controls.Cast<Control>().ToList())
        {
            host.Controls.Remove(c);
            c.Dispose();
        }
    }

    private Dictionary<string, Color> HabitColorMap()
    {
        return _habits.GetHabitsFor(_username)
            .ToDictionary(h => h.Name, h => HabitColors.ToColor(h.Color), StringComparer.OrdinalIgnoreCase);
    }

    private void RefreshAll()
    {
        RefreshHabits();
        RefreshHistory();
        RefreshCalendar();
    }

    private void RefreshHabits()
    {
        Clear(flowHabits);
        Clear(flowLegend);

        DateOnly today = Today();
        var items = _habits.GetHabitsFor(_username)
            .Select(h => new HabitItem(h.Name, ParseMode(h.Mode), h.Color))
            .ToList();

        var logCounts = items.Select(h => _logs.CountLogs(_username, h.Name)).ToList();
        var streaks = items.Select(h => _logs.GetStreak(_username, h.Name, today)).ToList();
        var doneToday = items.Select(h => _logs.IsLoggedOn(_username, h.Name, today)).ToList();

        int totalLogs = logCounts.Sum();
        var segments = new List<DonutSegment>();

        for (int i = 0; i < items.Count; i++)
        {
            HabitItem h = items[i];
            string name = h.Name;
            var color = HabitColors.ToColor(h.Color);
            int logs = logCounts[i];

            var row = new HabitRow(name, Subtitle(h), StreakText(h, streaks[i]), color, doneToday[i], h.Mode == HabitMode.Stop)
            {
                Margin = new Padding(0, 0, 0, 12)
            };
            row.LogRequested += (_, _) => OpenLogDialog(name);
            row.RenameRequested += (_, _) => RenameHabit(name);
            row.DeleteRequested += (_, _) => DeleteHabit(name);
            flowHabits.Controls.Add(row);

            int percent = totalLogs == 0 ? 0 : (int)Math.Round(logs * 100.0 / totalLogs);
            flowLegend.Controls.Add(new LegendRow(color, name, percent + "%"));

            segments.Add(new DonutSegment { Name = name, Value = logs, Color = color });
        }

        donutChart.SetData(segments, totalLogs.ToString(), "total logs");

        flowHabits.PerformLayout();
        ResizeRows(flowLegend);
        Theme.Apply(flowHabits);
        Theme.Apply(flowLegend);
        RefreshBanner();
    }

    private void RefreshBanner()
    {
        DateOnly today = Today();
        var habits = _habits.GetHabitsFor(_username);
        int pending = habits.Count(h => !_logs.IsLoggedOn(_username, h.Name, today));
        lblBanner.Text = BannerText(habits.Count, pending);
    }

    private static string BannerText(int total, int pending)
    {
        if (total == 0) return "Add your first habit to start tracking.";
        if (pending == 0) return "All done for today. Nice work!";

        string noun = pending == 1 ? "habit still needs" : "habits still need";
        if (DateTime.Now.Hour >= ReminderHour)
        {
            return $"Reminder: {pending} {noun} a log before midnight or the streak ends.";
        }

        return $"{pending} {noun} a log today.";
    }

    private void RefreshHistory()
    {
        var colors = HabitColorMap();

        var logs = _logs.GetAllLogs(_username)
            .OrderByDescending(l => l.Date)
            .ThenByDescending(l => l.LoggedAt)
            .ToList();

        Clear(_historyPanel);

        if (logs.Count == 0)
        {
            _historyPanel.Controls.Add(new Label
            {
                Text = "No logs yet.",
                AutoSize = false,
                Height = 48,
                Tag = "muted",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(16, 0, 0, 0)
            });
        }

        foreach (HabitLog log in logs)
        {
            Color color = colors.TryGetValue(log.HabitName, out Color found) ? found : Theme.Current.Accent;
            _historyPanel.Controls.Add(new LogCard(log.HabitName, color, log.Date, log.Note));
        }

        _historyPanel.PerformLayout();
        Theme.Apply(_historyPanel);
    }

    private void CenterCalendar(Panel host)
    {
        int x = Math.Max(host.Padding.Left, (host.ClientSize.Width - _calendar.Width) / 2);
        int y = host.Padding.Top;
        if (_calendar.Location != new Point(x, y))
        {
            _calendar.Location = new Point(x, y);
        }
    }

    private void RefreshCalendar()
    {
        _calendar.BoldedDates = _logs.GetAllLogs(_username)
            .Select(l => l.Date.ToDateTime(TimeOnly.MinValue))
            .Distinct()
            .ToArray();

        ShowJournal(_calendar.SelectionStart);
    }

    private void ShowJournal(DateTime day)
    {
        DateOnly date = DateOnly.FromDateTime(day);
        var colors = HabitColorMap();

        var entries = _logs.GetAllLogs(_username)
            .Where(l => l.Date == date)
            .OrderBy(l => l.LoggedAt)
            .ToList();

        Clear(_journalPanel);

        _journalPanel.Controls.Add(new Label
        {
            Text = date.ToString("dddd, MMMM d, yyyy"),
            AutoSize = false,
            Height = 52,
            Font = new Font("Segoe UI Semibold", 15F),
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(8, 0, 0, 4)
        });

        if (entries.Count == 0)
        {
            _journalPanel.Controls.Add(new Label
            {
                Text = "No logs on this day.",
                AutoSize = false,
                Height = 48,
                Tag = "muted",
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(16, 0, 0, 0)
            });
        }

        foreach (HabitLog entry in entries)
        {
            Color color = colors.TryGetValue(entry.HabitName, out Color found) ? found : Theme.Current.Accent;
            _journalPanel.Controls.Add(new JournalCard(entry.HabitName, color, entry.Note));
        }

        _journalPanel.PerformLayout();
        Theme.Apply(_journalPanel);
    }

    private void OnThemeChanged(object? sender, EventArgs e)
    {
        Theme.Apply(_historyPanel);
        Theme.Apply(_journalPanel);
    }

    private void OnClockTick()
    {
        DateOnly today = Today();
        if (today != _shownDay)
        {
            _shownDay = today;
            lblDate.Text = DateTime.Today.ToString("dddd, MMMM d");
            RefreshAll();
            return;
        }

        RefreshBanner();
    }

    private void OpenLogDialog(string habitName)
    {
        DateOnly today = Today();
        bool alreadyLogged = _logs.IsLoggedOn(_username, habitName, today);
        bool stopMode = _habits.GetHabitsFor(_username)
            .Any(h => h.Name.Equals(habitName, StringComparison.OrdinalIgnoreCase) && h.Mode == HabitModes.Stop);

        using var dialog = new LogHabitForm(
            habitName,
            today,
            _logs.GetNote(_username, habitName, today),
            alreadyLogged,
            stopMode);

        DialogResult result = dialog.ShowDialog(this);

        if (result == DialogResult.OK)
        {
            _logs.SaveLog(_username, habitName, today, dialog.Note);
        }
        else if (result == DialogResult.No)
        {
            _logs.RemoveLog(_username, habitName, today);
        }
        else
        {
            return;
        }

        RefreshAll();
    }
}
