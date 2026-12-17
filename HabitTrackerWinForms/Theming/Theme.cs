using System.Runtime.InteropServices;

namespace HabitTrackerWinForms;

public interface IThemed
{
    void ApplyTheme(Palette p);
}

public sealed record Palette(
    Color Background,
    Color Surface,
    Color Sidebar,
    Color Border,
    Color Text,
    Color TextMuted,
    Color Accent,
    Color AccentHover,
    Color AccentText,
    Color AccentSoft,
    Color InputBack,
    Color Danger);

public static class Theme
{
    private static Color H(string hex) => ColorTranslator.FromHtml(hex);

    public static readonly Palette Light = new(
        Background: H("#F2F6FC"), Surface: H("#FFFFFF"), Sidebar: H("#E3EDFB"), Border: H("#CFDDF3"),
        Text: H("#0F1F3D"), TextMuted: H("#5B6B8A"),
        Accent: H("#2563EB"), AccentHover: H("#1D4ED8"), AccentText: H("#FFFFFF"), AccentSoft: H("#D6E4FB"),
        InputBack: H("#FFFFFF"), Danger: H("#DC2626"));

    public static readonly Palette Dark = new(
        Background: H("#0B1220"), Surface: H("#121C30"), Sidebar: H("#0E1627"), Border: H("#223250"),
        Text: H("#E6EEFC"), TextMuted: H("#8FA3C7"),
        Accent: H("#3B82F6"), AccentHover: H("#60A5FA"), AccentText: H("#FFFFFF"), AccentSoft: H("#172A4D"),
        InputBack: H("#0F1A2E"), Danger: H("#F87171"));

    public static event EventHandler? Changed;

    public static bool IsDark { get; private set; }

    public static Palette Current => IsDark ? Dark : Light;

    public static void Toggle()
    {
        IsDark = !IsDark;
        Changed?.Invoke(null, EventArgs.Empty);
    }

    public static void Apply(Control c)
    {
        var p = Current;

        if (c is IThemed themed)
        {
            themed.ApplyTheme(p);
        }
        else
        {
            switch (c)
            {
                case Form f:
                    f.BackColor = p.Background;
                    f.ForeColor = p.Text;
                    break;
                case Button b:
                    StyleButton(b, p);
                    break;
                case TextBox t:
                    t.BackColor = p.InputBack;
                    t.ForeColor = p.Text;
                    break;
                case CheckBox cb:
                    cb.ForeColor = p.Text;
                    cb.BackColor = Color.Transparent;
                    break;
                case Label l:
                    l.BackColor = Color.Transparent;
                    if (!l.AutoSize) l.TextAlign = ToMiddle(l.TextAlign);
                    l.ForeColor = (l.Tag as string) switch
                    {
                        "muted" => p.TextMuted,
                        "accent" => p.Accent,
                        "error" => p.Danger,
                        _ => p.Text
                    };
                    break;
                case ListBox list:
                    list.BackColor = p.Background;
                    list.ForeColor = p.Text;
                    break;
                case RichTextBox rich:
                    rich.BackColor = p.InputBack;
                    rich.ForeColor = p.Text;
                    break;
                case MonthCalendar cal:
                    cal.BackColor = p.Surface;
                    cal.ForeColor = p.Text;
                    cal.TitleBackColor = p.Accent;
                    cal.TitleForeColor = p.AccentText;
                    cal.TrailingForeColor = p.TextMuted;
                    break;
                case Panel panel:
                    panel.BackColor = (panel.Tag as string) switch
                    {
                        "sidebar" => p.Sidebar,
                        "surface" => p.Surface,
                        "banner" => p.AccentSoft,
                        _ => p.Background
                    };
                    break;
            }
        }

        foreach (Control child in c.Controls)
        {
            Apply(child);
        }
    }

    private static ContentAlignment ToMiddle(ContentAlignment a) => a switch
    {
        ContentAlignment.TopLeft => ContentAlignment.MiddleLeft,
        ContentAlignment.TopCenter => ContentAlignment.MiddleCenter,
        ContentAlignment.TopRight => ContentAlignment.MiddleRight,
        _ => a
    };

    public static void StyleButton(Button b, Palette p)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Cursor = b.Enabled ? Cursors.Hand : Cursors.Default;
        var fa = b.FlatAppearance;


        if (!b.Enabled)
        {
            b.BackColor = p.Border;
            b.ForeColor = p.TextMuted;
            fa.BorderSize = 0;
            return;
        }

        switch (b.Tag as string)
        {
            case "primary":
                b.BackColor = p.Accent;
                b.ForeColor = p.AccentText;
                fa.BorderSize = 0;
                fa.MouseOverBackColor = p.AccentHover;
                fa.MouseDownBackColor = p.AccentHover;
                break;
            case "nav":
                b.BackColor = p.Sidebar;
                b.ForeColor = p.TextMuted;
                fa.BorderSize = 0;
                fa.MouseOverBackColor = p.AccentSoft;
                fa.MouseDownBackColor = p.AccentSoft;
                break;
            case "nav-active":
                b.BackColor = p.AccentSoft;
                b.ForeColor = p.Accent;
                fa.BorderSize = 0;
                fa.MouseOverBackColor = p.AccentSoft;
                fa.MouseDownBackColor = p.AccentSoft;
                break;
            case "choice-on":
                b.BackColor = p.AccentSoft;
                b.ForeColor = p.Accent;
                fa.BorderSize = 2;
                fa.BorderColor = p.Accent;
                fa.MouseOverBackColor = p.AccentSoft;
                fa.MouseDownBackColor = p.AccentSoft;
                break;
            default:
                b.BackColor = p.Surface;
                b.ForeColor = p.Text;
                fa.BorderSize = 1;
                fa.BorderColor = p.Border;
                fa.MouseOverBackColor = p.AccentSoft;
                fa.MouseDownBackColor = p.AccentSoft;
                break;
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    public static void ApplyTitleBar(Form f)
    {
        if (!f.IsHandleCreated) return;
        int v = IsDark ? 1 : 0;
        try { DwmSetWindowAttribute(f.Handle, 20, ref v, sizeof(int)); }
        catch { }
    }
}
