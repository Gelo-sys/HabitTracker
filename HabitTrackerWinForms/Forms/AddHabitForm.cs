namespace HabitTrackerWinForms;

public partial class AddHabitForm : ThemedForm
{
    private readonly Color _color;
    private HabitMode? _mode;

    public string HabitName => txtName.Text.Trim();

    public HabitMode Mode => _mode ?? HabitMode.Keep;

    public AddHabitForm(Color color)
    {
        _color = color;
        InitializeComponent();
        InputField.ReplaceIn(txtName, new Size(404, 46));
        UpdateState();
    }

    private void txtName_TextChanged(object? sender, EventArgs e) => UpdateState();

    private void btnKeep_Click(object? sender, EventArgs e) => Choose(HabitMode.Keep);

    private void btnStop_Click(object? sender, EventArgs e) => Choose(HabitMode.Stop);

    private void Choose(HabitMode mode)
    {
        _mode = mode;
        btnKeep.Tag = mode == HabitMode.Keep ? "choice-on" : null;
        btnStop.Tag = mode == HabitMode.Stop ? "choice-on" : null;
        lblExplain.Text = mode == HabitMode.Keep
            ? "We'll track your streak: the days in a row you log this habit."
            : "We'll track the days in a row you stayed clean.";
        Theme.Apply(pnlChoices);
        UpdateState();
    }

    private void UpdateState()
    {
        btnAdd.Enabled = HabitName.Length > 0 && _mode.HasValue;
        Theme.Apply(btnAdd);
    }

    private void pnlSwatch_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(_color);
        e.Graphics.FillEllipse(brush, 1, 1, pnlSwatch.Width - 3, pnlSwatch.Height - 3);
    }
}
