#nullable disable
namespace HabitTrackerWinForms;

partial class LogHabitForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHabit;
    private Label lblDate;
    private Label lblNote;
    private TextBox txtNote;
    private InputField inputNote;
    private Button btnRemove;
    private Button btnCancel;
    private Button btnSave;

    private void InitializeComponent()
    {
        lblHabit = new Label();
        lblDate = new Label();
        lblNote = new Label();
        txtNote = new TextBox();
        inputNote = new InputField(txtNote);
        btnRemove = new Button();
        btnCancel = new Button();
        btnSave = new Button();
        SuspendLayout();
        //
        // lblHabit
        //
        lblHabit.AutoSize = false;
        lblHabit.Font = new Font("Segoe UI Semibold", 16F);
        lblHabit.Location = new Point(24, 18);
        lblHabit.Name = "lblHabit";
        lblHabit.Size = new Size(412, 36);
        lblHabit.TabIndex = 0;
        lblHabit.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblDate
        //
        lblDate.AutoSize = false;
        lblDate.Location = new Point(26, 58);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(408, 24);
        lblDate.TabIndex = 1;
        lblDate.Tag = "muted";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblNote
        //
        lblNote.AutoSize = false;
        lblNote.Location = new Point(26, 92);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(408, 24);
        lblNote.TabIndex = 2;
        lblNote.Tag = "muted";
        lblNote.Text = "Notes (optional)";
        lblNote.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtNote
        //
        txtNote.BorderStyle = BorderStyle.FixedSingle;
        txtNote.Font = new Font("Segoe UI", 10.5F);
        txtNote.Location = new Point(26, 118);
        txtNote.MaxLength = 500;
        txtNote.Multiline = true;
        txtNote.Name = "txtNote";
        txtNote.ScrollBars = ScrollBars.Vertical;
        txtNote.Size = new Size(408, 120);
        txtNote.TabIndex = 3;
        //
        // btnRemove
        //
        inputNote.Location = new Point(26, 118);
        inputNote.Name = "inputNote";
        inputNote.Size = new Size(408, 120);
        inputNote.TabIndex = 3;
        btnRemove.DialogResult = DialogResult.No;
        btnRemove.Location = new Point(26, 268);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(120, 40);
        btnRemove.TabIndex = 4;
        btnRemove.Text = "Remove log";
        btnRemove.UseVisualStyleBackColor = true;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(230, 268);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 40);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        //
        // btnSave
        //
        btnSave.DialogResult = DialogResult.OK;
        btnSave.Location = new Point(338, 268);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(96, 40);
        btnSave.Tag = "primary";
        btnSave.TabIndex = 6;
        btnSave.UseVisualStyleBackColor = true;
        //
        // LogHabitForm
        //
        ClientSize = new Size(460, 340);
        Controls.Add(lblHabit);
        Controls.Add(lblDate);
        Controls.Add(lblNote);
        Controls.Add(inputNote);
        Controls.Add(btnRemove);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LogHabitForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Log habit";
        ResumeLayout(false);
    }
}
