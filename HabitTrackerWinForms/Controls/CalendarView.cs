using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace HabitTrackerWinForms;

public sealed class CalendarView : Control, IThemed
{
    private const int HeaderHeight = 48;
    private const int WeekdayHeight = 30;
    private const int RowHeight = 36;
    private const int Side = 8;

    private Palette _p = Theme.Current;
    private DateTime _month;
    private DateTime _selected;
    private HashSet<DateOnly> _marked = new();

    public event EventHandler<DateRangeEventArgs>? DateSelected;

    public CalendarView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Size = new Size(340, HeaderHeight + WeekdayHeight + RowHeight * 6 + 12);
        _selected = DateTime.Today;
        _month = new DateTime(_selected.Year, _selected.Month, 1);
    }

    public DateTime SelectionStart
    {
        get => _selected;
        set
        {
            _selected = value.Date;
            _month = new DateTime(value.Year, value.Month, 1);
            Invalidate();
        }
    }

    public DateTime[] BoldedDates
    {
        set
        {
            _marked = value.Select(DateOnly.FromDateTime).ToHashSet();
            Invalidate();
        }
    }

    public void ApplyTheme(Palette p)
    {
        _p = p;
        BackColor = Parent?.BackColor ?? p.Surface;
        Invalidate();
    }

    private float CellWidth() => (Width - Side * 2) / 7f;

    private DateTime GridStart() => _month.AddDays(-(int)_month.DayOfWeek);

    private Rectangle PrevRect() => new(Side, 10, 36, 28);

    private Rectangle NextRect() => new(Width - Side - 36, 10, 36, 28);

    private DateTime? DayAt(Point pt)
    {
        int top = HeaderHeight + WeekdayHeight;
        if (pt.Y < top || pt.Y >= top + RowHeight * 6) return null;
        if (pt.X < Side || pt.X > Width - Side) return null;

        int col = (int)((pt.X - Side) / CellWidth());
        int row = (pt.Y - top) / RowHeight;
        return GridStart().AddDays(row * 7 + col);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;

        if (PrevRect().Contains(e.Location))
        {
            _month = _month.AddMonths(-1);
            Invalidate();
            return;
        }

        if (NextRect().Contains(e.Location))
        {
            _month = _month.AddMonths(1);
            Invalidate();
            return;
        }

        DateTime? day = DayAt(e.Location);
        if (day == null) return;

        _selected = day.Value.Date;
        if (_selected.Month != _month.Month || _selected.Year != _month.Year)
        {
            _month = new DateTime(_selected.Year, _selected.Month, 1);
        }

        Invalidate();
        DateSelected?.Invoke(this, new DateRangeEventArgs(_selected, _selected));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using var titleFont = new Font("Segoe UI Semibold", 11F);
        using var dayFont = new Font("Segoe UI", 10F);
        using var arrowFont = new Font("Segoe UI Semibold", 12F);
        using var textBrush = new SolidBrush(_p.Text);
        using var mutedBrush = new SolidBrush(_p.TextMuted);
        using var accentBrush = new SolidBrush(_p.Accent);
        using var accentTextBrush = new SolidBrush(_p.AccentText);
        using var centered = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        g.DrawString(_month.ToString("MMMM yyyy"), titleFont, textBrush,
            new RectangleF(0, 0, Width, HeaderHeight), centered);
        g.DrawString("\u2039", arrowFont, accentBrush, PrevRect(), centered);
        g.DrawString("\u203A", arrowFont, accentBrush, NextRect(), centered);

        string[] names = { "Su", "Mo", "Tu", "We", "Th", "Fr", "Sa" };
        float cellW = CellWidth();
        for (int c = 0; c < 7; c++)
        {
            g.DrawString(names[c], dayFont, mutedBrush,
                new RectangleF(Side + c * cellW, HeaderHeight, cellW, WeekdayHeight), centered);
        }

        DateTime start = GridStart();
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        for (int i = 0; i < 42; i++)
        {
            DateTime day = start.AddDays(i);
            int row = i / 7;
            int col = i % 7;

            var cell = new RectangleF(Side + col * cellW, HeaderHeight + WeekdayHeight + row * RowHeight, cellW, RowHeight);
            var circle = new RectangleF(cell.X + (cellW - 30) / 2f, cell.Y + 3, 30, 30);

            DateOnly d = DateOnly.FromDateTime(day);
            bool isSelected = d == DateOnly.FromDateTime(_selected);
            bool inMonth = day.Month == _month.Month;

            if (isSelected)
            {
                g.FillEllipse(accentBrush, circle);
            }
            else if (d == today)
            {
                using var ring = new Pen(_p.Accent, 1.5f);
                g.DrawEllipse(ring, circle);
            }

            Brush brush = isSelected ? accentTextBrush : (inMonth ? textBrush : mutedBrush);
            g.DrawString(day.Day.ToString(), dayFont, brush, circle, centered);

            if (_marked.Contains(d) && !isSelected)
            {
                using var dot = new SolidBrush(_p.Accent);
                g.FillEllipse(dot, cell.X + cellW / 2f - 2.5f, cell.Bottom - 7, 5, 5);
            }
        }
    }
}
