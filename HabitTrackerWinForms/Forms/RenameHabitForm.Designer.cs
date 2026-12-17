#nullable disable
namespace HabitTrackerWinForms;

partial class RenameHabitForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblName;
    private TextBox txtName;
    private InputField inputName;
    private Button btnCancel;
    private Button btnSave;

    private void InitializeComponent()
    {
        lblName = new Label();
        txtName = new TextBox();
        inputName = new InputField(txtName);
        btnCancel = new Button();
        btnSave = new Button();
        SuspendLayout();
        //
        // lblName
        //
        lblName.AutoSize = false;
        lblName.Location = new Point(26, 24);
        lblName.Name = "lblName";
        lblName.Size = new Size(368, 24);
        lblName.TabIndex = 0;
        lblName.Tag = "muted";
        lblName.Text = "Habit name";
        lblName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtName
        //
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 11F);
        txtName.Location = new Point(26, 50);
        txtName.MaxLength = 40;
        txtName.Name = "txtName";
        txtName.Size = new Size(368, 32);
        txtName.TabIndex = 1;
        //
        // btnCancel
        //
        inputName.Location = new Point(26, 50);
        inputName.Name = "inputName";
        inputName.Size = new Size(368, 46);
        inputName.TabIndex = 1;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(200, 124);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 40);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        //
        // btnSave
        //
        btnSave.DialogResult = DialogResult.OK;
        btnSave.Location = new Point(304, 124);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 40);
        btnSave.Tag = "primary";
        btnSave.TabIndex = 3;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        //
        // RenameHabitForm
        //
        ClientSize = new Size(420, 190);
        Controls.Add(lblName);
        Controls.Add(inputName);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RenameHabitForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Edit habit";
        ResumeLayout(false);
    }
}
