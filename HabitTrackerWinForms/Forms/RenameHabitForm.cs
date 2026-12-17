namespace HabitTrackerWinForms;

public partial class RenameHabitForm : ThemedForm
{
    public RenameHabitForm(string currentName)
    {
        InitializeComponent();
        txtName.Text = currentName;
        InputField.ReplaceIn(txtName, new Size(368, 46));
    }

    public string NewName => txtName.Text.Trim();
}
