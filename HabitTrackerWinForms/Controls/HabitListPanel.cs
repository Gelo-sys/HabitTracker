namespace HabitTrackerWinForms;

public sealed class HabitListPanel : Panel
{
    public HabitListPanel()
    {
        AutoScroll = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        PerformLayout();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        int width = Math.Max(0, ClientSize.Width - Padding.Horizontal);
        int y = Padding.Top;

        foreach (Control child in Controls)
        {
            child.Width = width - child.Margin.Horizontal;
            child.Location = new Point(Padding.Left + child.Margin.Left, y + child.Margin.Top);
            y += child.Margin.Top + child.Height + child.Margin.Bottom;
        }

        AutoScrollMinSize = new Size(0, y + Padding.Bottom);
    }
}
