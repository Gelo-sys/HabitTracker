using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace HabitTrackerWinForms;

public sealed class JournalCard : Panel, IThemed
{
    private readonly string _habitName;
    private readonly Color _color;
    private readonly string _note;
    private Palette _p = Theme.Current;

    public JournalCard(string habitName, Color color, string? note)
    {
        _habitName = habitName;
        _color = color;
        _note = string.IsNullOrWhiteSpace(note)
            ? "No note"
            : note.Trim().Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ');

        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 88;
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
        using var noteFont = new Font("Segoe UI", 9.5F);
        using var nameBrush = new SolidBrush(_p.Text);
        using var noteBrush = new SolidBrush(_p.TextMuted);

        using var nameFmt = new StringFormat
        {
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter,
            LineAlignment = StringAlignment.Center
        };
        using var noteFmt = new StringFormat
        {
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter,
            LineAlignment = StringAlignment.Center
        };

        g.DrawString(_habitName, nameFont, nameBrush, new RectangleF(textX, blockTop, textWidth, 24), nameFmt);
        g.DrawString(_note, noteFont, noteBrush, new RectangleF(textX, blockTop + 26, textWidth, 20), noteFmt);
    }
}
