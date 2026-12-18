namespace HabitTrackerWinForms;

public sealed class InputField : Panel, IThemed
{
    private const float Radius = 12f;
    private readonly TextBox _input;
    private Palette _p = Theme.Current;

    public InputField(TextBox input)
    {
        _input = input;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(16, 11, 16, 11);

        _input.BorderStyle = BorderStyle.None;
        _input.Dock = DockStyle.Fill;
        _input.Enter += (_, _) => Invalidate();
        _input.Leave += (_, _) => Invalidate();
        Controls.Add(_input);
    }

    public static InputField ReplaceIn(TextBox input, Size size)
    {
        Control parent = input.Parent ?? throw new InvalidOperationException("The input has no parent.");
        int index = parent.Controls.GetChildIndex(input);
        Point location = input.Location;
        Padding margin = input.Margin;

        var field = new InputField(input) { Size = size, Location = location, Margin = margin };
        parent.Controls.Add(field);
        parent.Controls.SetChildIndex(field, index);
        return field;
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        _input.BorderStyle = BorderStyle.None;

        int innerWidth = Math.Max(0, ClientSize.Width - Padding.Horizontal);
        int innerHeight = Math.Max(0, ClientSize.Height - Padding.Vertical);

        if (_input.Multiline)
        {
            _input.Dock = DockStyle.None;
            _input.Location = new Point(Padding.Left, Padding.Top);
            _input.Size = new Size(innerWidth, innerHeight);
            return;
        }

        _input.Dock = DockStyle.None;
        _input.Left = Padding.Left;
        _input.Width = innerWidth;
        _input.Top = Math.Max(0, (ClientSize.Height - _input.PreferredHeight) / 2);
    }

    public void ApplyTheme(Palette p)
    {
        _p = p;
        BackColor = Parent?.BackColor ?? p.Background;
        _input.BorderStyle = BorderStyle.None;
        _input.BackColor = p.InputBack;
        _input.ForeColor = p.Text;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var path = Gfx.RoundedRect(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), Radius);
        using var fill = new SolidBrush(_p.InputBack);
        using var border = new Pen(_input.Focused ? _p.Accent : _p.Border);
        g.FillPath(fill, path);
        g.DrawPath(border, path);
    }
}
