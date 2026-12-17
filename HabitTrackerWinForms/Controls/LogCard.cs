using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace HabitTrackerWinForms;

public sealed class LogCard : Panel, IThemed
{
    private readonly string _habitName;
    private readonly Color _color;
    private readonly string _detail;
    private Palette _p = Theme.Current;

    public LogCard(string habitName, Color color, DateOnly date, string? note)
    {
        _habitName = habitName;
        _color = color;
        string noteText = string.IsNullOrWhiteSpace(note)
            ? "No note"
            : note.Trim().Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');
        _detail = $"{date:ddd, MMM d yyyy}  \u00B7  {noteText}";

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 76;
        Margin = new Padding(0, 0, 0, 10);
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
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        var card = new RectangleF(0.5f, 0.5f, Width - 1, Height - 1);
        using (var path = Gfx.RoundedRect(card, 14f))
        using (var fill = new SolidBrush(_p.Surface))
        using (var border = new Pen(_p.Border))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        using (var dot = new SolidBrush(_color))
        {
            g.FillEllipse(dot, 20, (Height - 14) / 2f, 14, 14);
        }

        float textX = 48;
        float textWidth = Width - textX - 18;
        float blockTop = (Height - 46) / 2f;

        using var nameFont = new Font("Segoe UI Semibold", 11F);
        using var detailFont = new Font("Segoe UI", 9F);
        using var nameBrush = new SolidBrush(_p.Text);
        using var detailBrush = new SolidBrush(_p.TextMuted);

        using var fmt = new StringFormat
        {
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter,
            LineAlignment = StringAlignment.Center
        };

        g.DrawString(_habitName, nameFont, nameBrush, new RectangleF(textX, blockTop, textWidth, 24), fmt);
        g.DrawString(_detail, detailFont, detailBrush, new RectangleF(textX, blockTop + 26, textWidth, 20), fmt);
    }
}
