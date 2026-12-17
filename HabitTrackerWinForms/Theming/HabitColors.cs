namespace HabitTrackerWinForms;

public static class HabitColors
{
    public static readonly string[] Hex =
    {
        "#E72323",
        "#63EE8B",
        "#9523E7",
        "#EEDC63",
        "#23C6E7",
        "#EE63AE",
        "#53E723",
        "#6963EE",
        "#E76423",
        "#63EEBA",
        "#D623E7",
        "#D1EE63",
        "#2384E7",
        "#EE6380",
        "#23E733",
        "#9763EE",
        "#E7A623",
        "#63EEE8",
        "#E723B5",
        "#A2EE63",
        "#2343E7",
        "#EE7563",
        "#23E775",
        "#C663EE"
    };

    public static readonly Color[] All = Hex.Select(ToColor).ToArray();

    public static Color ForIndex(int index) => All[index % All.Length];

    public static string NextUnused(IEnumerable<string> used)
    {
        var taken = new HashSet<string>(used, StringComparer.OrdinalIgnoreCase);
        return Hex.FirstOrDefault(c => !taken.Contains(c)) ?? Hex[0];
    }

    public static Color ToColor(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return ColorTranslator.FromHtml(Hex[0]);
        }

        try
        {
            return ColorTranslator.FromHtml(hex);
        }
        catch (ArgumentException)
        {
            return ColorTranslator.FromHtml(Hex[0]);
        }
    }
}
