namespace HabitTrackerWinForms;

public sealed class InputField : Panel, IThemed
{
    private const float Radius = 12f;
    private readonly TextBox _input;
    private Palette _p = Theme.Current;

    private const int RevealAreaWidth = 36;
    private const int RevealRightGap = 8;
    private readonly ToolTip _tip = new();
    private bool _revealToggle;
    private bool _revealHover;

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

    /// <summary>Shows an eye icon on the right side of the field that reveals or hides the password.</summary>
    [System.ComponentModel.DefaultValue(false)]
    public bool RevealToggle
    {
        get => _revealToggle;
        set
        {
            if (_revealToggle == value) return;
            _revealToggle = value;
            _tip.SetToolTip(this, value ? (PasswordVisible ? "Hide password" : "Show password") : null);
            PerformLayout();
            Invalidate();
        }
    }

    /// <summary>True while the password is shown as plain text.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool PasswordVisible
    {
        get => !_input.UseSystemPasswordChar;
        set
        {
            _input.UseSystemPasswordChar = !value;
            if (_revealToggle) _tip.SetToolTip(this, value ? "Hide password" : "Show password");
            Invalidate();
        }
    }

    private Rectangle RevealBounds =>
        new(Width - RevealAreaWidth - RevealRightGap, 0, RevealAreaWidth, Height);

    private void SetRevealHover(bool hover)
    {
        if (_revealHover == hover) return;
        _revealHover = hover;
        Cursor = hover ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        SetRevealHover(_revealToggle && RevealBounds.Contains(e.Location));
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetRevealHover(false);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (!_revealToggle || e.Button != MouseButtons.Left || !RevealBounds.Contains(e.Location)) return;

        PasswordVisible = !PasswordVisible;
        _input.Focus();
        _input.SelectionStart = _input.TextLength;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _tip.Dispose();
        base.Dispose(disposing);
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

        if (_input.Multiline)
        {
            // Keep a multiline box (e.g. notes) fully inside the rounded border, with no native scrollbar or border on top of it.
            _input.ScrollBars = ScrollBars.None;
            _input.Dock = DockStyle.None;
            _input.SetBounds(
                Padding.Left,
                Padding.Top,
                Math.Max(0, ClientSize.Width - Padding.Horizontal),
                Math.Max(0, ClientSize.Height - Padding.Vertical));
            return;
        }

        _input.Dock = DockStyle.None;
        _input.Left = Padding.Left;
        int reserved = _revealToggle ? RevealAreaWidth + RevealRightGap - Padding.Right : 0;
        _input.Width = Math.Max(0, ClientSize.Width - Padding.Horizontal - reserved);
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

        if (_revealToggle) DrawEye(g);
    }

    private void DrawEye(Graphics g)
    {
        Rectangle r = RevealBounds;
        float cx = r.Left + r.Width / 2f;
        float cy = r.Top + r.Height / 2f;
        Color color = _revealHover ? _p.Text : _p.TextMuted;

        using var pen = new Pen(color, 1.7f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
        using var eye = new System.Drawing.Drawing2D.GraphicsPath();
        eye.AddBezier(cx - 10, cy, cx - 5, cy - 7.5f, cx + 5, cy - 7.5f, cx + 10, cy);
        eye.AddBezier(cx + 10, cy, cx + 5, cy + 7.5f, cx - 5, cy + 7.5f, cx - 10, cy);
        g.DrawPath(pen, eye);
        g.DrawEllipse(pen, cx - 3f, cy - 3f, 6f, 6f);

        if (PasswordVisible)
        {
            using var gap = new Pen(_p.InputBack, 4.5f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round };
            g.DrawLine(gap, cx - 8, cy + 8, cx + 8, cy - 8);
            g.DrawLine(pen, cx - 8, cy + 8, cx + 8, cy - 8);
        }
    }
}
