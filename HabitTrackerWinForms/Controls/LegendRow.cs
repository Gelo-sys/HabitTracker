namespace HabitTrackerWinForms;

public sealed class LegendRow : Control, IThemed
{
    private Palette _p = Theme.Current;
    private readonly Color _color;
    private readonly string _name;
    private readonly string _percent;

    public LegendRow(Color color, string name, string percent)
    {
        _color = color;
        _name = name;
        _percent = percent;
        Height = 32;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    public void ApplyTheme(Palette p)
    {
        _p = p;
        BackColor = Parent?.BackColor ?? p.Sidebar;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float s = DeviceDpi / 96f;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        float dot = 12 * s;
        using (var brush = new SolidBrush(_color))
        {
            g.FillEllipse(brush, 2 * s, (Height - dot) / 2f, dot, dot);
        }

        int percentWidth = (int)(48 * s);
        int left = (int)(26 * s);
        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(g, _name, Font, new Rectangle(left, 0, Width - left - percentWidth, Height),
            _p.Text, flags | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _percent, Font, new Rectangle(Width - percentWidth, 0, percentWidth, Height),
            _p.TextMuted, flags | TextFormatFlags.Right);
    }
}
