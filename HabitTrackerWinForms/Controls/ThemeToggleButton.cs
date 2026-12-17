namespace HabitTrackerWinForms;

public sealed class ThemeToggleButton : Button, IThemed
{
    public ThemeToggleButton()
    {
        TextAlign = ContentAlignment.MiddleCenter;
        Click += (_, _) => Theme.Toggle();
    }

    public void ApplyTheme(Palette p)
    {
        Text = Theme.IsDark ? "\u2600  Light mode" : "\u263E  Dark mode";
        Tag = null;
        Theme.StyleButton(this, p);
    }
}
