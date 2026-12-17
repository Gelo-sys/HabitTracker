using System.Drawing.Drawing2D;

namespace HabitTrackerWinForms;

public sealed class DonutSegment
{
    public string Name { get; init; } = "";
    public double Value { get; init; }
    public Color Color { get; init; }
}

public sealed class DonutChart : Control, IThemed
{
    private const float SeamOverlap = 0.35f;
    private Palette _p = Theme.Current;
    private List<DonutSegment> _segments = new();

    public string CenterTop { get; set; } = "";
    public string CenterBottom { get; set; } = "";

    public DonutChart()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    public void SetData(IEnumerable<DonutSegment> segments, string centerTop, string centerBottom)
    {
        _segments = segments.ToList();
        CenterTop = centerTop;
        CenterBottom = centerBottom;
        Invalidate();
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
        float size = Math.Min(Width, Height);
        if (size < 20) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        float cx = Width / 2f;
        float cy = Height / 2f;
        float outerR = size / 2f - 2f;
        float thickness = size * 0.15f;
        float innerR = outerR - thickness;

        var visible = _segments.Where(s => s.Value > 0).ToList();
        double total = visible.Sum(s => s.Value);

        if (total <= 0)
        {
            using var track = new SolidBrush(_p.Border);
            using var ringPath = RingSegment(cx, cy, innerR, outerR, -90f, 360f);
            g.FillPath(track, ringPath);
        }
        else if (visible.Count == 1)
        {
            using var full = new SolidBrush(visible[0].Color);
            using var ringPath = RingSegment(cx, cy, innerR, outerR, -90f, 360f);
            g.FillPath(full, ringPath);
        }
        else
        {
            float start = -90f;
            foreach (var s in visible)
            {
                float sweep = (float)(s.Value / total * 360.0);
                using var path = RingSegment(cx, cy, innerR, outerR, start, sweep + SeamOverlap);
                using var brush = new SolidBrush(s.Color);
                g.FillPath(brush, path);
                start += sweep;
            }
        }

        float r = innerR;
        using var big = new Font(Font.FontFamily, size * 0.17f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var small = new Font(Font.FontFamily, size * 0.07f, FontStyle.Regular, GraphicsUnit.Pixel);
        using var bigBrush = new SolidBrush(_p.Text);
        using var smallBrush = new SolidBrush(_p.TextMuted);
        using var fmtTop = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far };
        using var fmtBottom = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
        g.DrawString(CenterTop, big, bigBrush, new RectangleF(cx - r, cy - r * 0.6f, r * 2, r * 0.6f + 2), fmtTop);
        g.DrawString(CenterBottom, small, smallBrush, new RectangleF(cx - r, cy + 2, r * 2, r * 0.5f), fmtBottom);
    }

    private static GraphicsPath RingSegment(float cx, float cy, float innerR, float outerR, float start, float sweep)
    {
        var path = new GraphicsPath();
        path.AddArc(cx - outerR, cy - outerR, outerR * 2, outerR * 2, start, sweep);
        path.AddArc(cx - innerR, cy - innerR, innerR * 2, innerR * 2, start + sweep, -sweep);
        path.CloseFigure();
        return path;
    }
}
