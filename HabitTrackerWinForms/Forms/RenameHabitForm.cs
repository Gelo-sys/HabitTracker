namespace HabitTrackerWinForms;

public partial class RenameHabitForm : ThemedForm
{
    public RenameHabitForm(string currentName)
    {
        InitializeComponent();
        txtName.Text = currentName;
    }

    public string NewName => txtName.Text.Trim();
}
