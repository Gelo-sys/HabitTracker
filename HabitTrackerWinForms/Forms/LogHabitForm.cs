namespace HabitTrackerWinForms;

public partial class LogHabitForm : ThemedForm
{
    public LogHabitForm(string habitName, DateOnly date, string? existingNote, bool alreadyLogged, bool stopMode)
    {
        InitializeComponent();

        Text = stopMode ? "Stayed clean" : "Log habit";
        lblHabit.Text = habitName;
        lblDate.Text = date.ToString("dddd, MMMM d, yyyy");
        txtNote.Text = existingNote ?? "";
        btnRemove.Visible = alreadyLogged;
        btnSave.Text = alreadyLogged ? "Save note" : (stopMode ? "Stayed clean" : "Log it");

        InputField.ReplaceIn(txtNote, new Size(408, 120));
    }

    public string? Note => string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();
}
