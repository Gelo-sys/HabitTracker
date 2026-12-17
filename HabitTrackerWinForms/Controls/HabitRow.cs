using System.Drawing.Drawing2D;

namespace HabitTrackerWinForms;

public sealed class HabitRow : Panel, IThemed
{
    private readonly Label _name;
    private readonly Label _sub;
    private readonly Label _streak;
    private readonly Button _logButton;
    private readonly Button _menuButton;
    private readonly ContextMenuStrip _menu;
    private Palette _p = Theme.Current;

    public Color HabitColor { get; }

    public event EventHandler? LogRequested;
    public event EventHandler? RenameRequested;
    public event EventHandler? DeleteRequested;

    public HabitRow(string name, string subtitle, string streakText, Color color, bool loggedToday, bool stopMode)
    {
        HabitColor = color;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        _name = new Label { Text = name, AutoSize = true, Font = new Font("Segoe UI Semibold", 12.5F) };
        _sub = new Label { Text = subtitle, AutoSize = true, Tag = "muted", Font = new Font("Segoe UI", 9.5F) };
        _streak = new Label
        {
            Text = streakText,
            Tag = "accent",
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 12, 0),
            Font = new Font("Segoe UI Semibold", 11F)
        };

        string logText = stopMode ? "Stayed clean" : "Log today";
        _logButton = new Button
        {
            Text = loggedToday ? logText + " \u2713" : logText,
            Tag = loggedToday ? null : "primary",
            Font = new Font("Segoe UI Semibold", 10F)
        };
        _logButton.Click += (_, _) => LogRequested?.Invoke(this, EventArgs.Empty);

        _menuButton = new Button
        {
            Text = "\u22EF",
            Font = new Font("Segoe UI", 12F)
        };

        _menu = new ContextMenuStrip();
        var rename = new ToolStripMenuItem("Edit name");
        rename.Click += (_, _) => RenameRequested?.Invoke(this, EventArgs.Empty);
        var delete = new ToolStripMenuItem("Delete habit");
        delete.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        _menu.Items.AddRange(new ToolStripItem[] { rename, delete });
        _menuButton.Click += (_, _) => _menu.Show(_menuButton, new Point(0, _menuButton.Height));

        Controls.AddRange(new Control[] { _name, _sub, _streak, _logButton, _menuButton });
        Height = 84;
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        float s = DeviceDpi / 96f;

        int textLeft = (int)(58 * s);
        _name.Location = new Point(textLeft, (int)(15 * s));
        _sub.Location = new Point(textLeft, (int)(46 * s));

        _menuButton.Size = new Size((int)(40 * s), (int)(40 * s));
        _menuButton.Location = new Point(Width - _menuButton.Width - (int)(16 * s), (Height - _menuButton.Height) / 2);

        _logButton.Size = new Size((int)(156 * s), (int)(40 * s));
        _logButton.Location = new Point(_menuButton.Left - _logButton.Width - (int)(10 * s), (Height - _logButton.Height) / 2);

        _streak.Size = new Size((int)(230 * s), Height);
        _streak.Location = new Point(_logButton.Left - _streak.Width - (int)(12 * s), 0);
    }

    public void ApplyTheme(Palette p)
    {
        _p = p;
        BackColor = Parent?.BackColor ?? p.Background;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float s = DeviceDpi / 96f;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var path = Gfx.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 14 * s);
        using var fill = new SolidBrush(_p.Surface);
        using var border = new Pen(_p.Border);
        g.FillPath(fill, path);
        g.DrawPath(border, path);

        float dot = 18 * s;
        using var dotBrush = new SolidBrush(HabitColor);
        g.FillEllipse(dotBrush, 24 * s, (Height - dot) / 2f, dot, dot);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _menu.Dispose();
        }
        base.Dispose(disposing);
    }
}
