#nullable disable
namespace HabitTrackerWinForms;

partial class AddHabitForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblName = new Label();
        txtName = new TextBox();
        inputName = new InputField(txtName);
        lblChoice = new Label();
        pnlChoices = new Panel();
        btnKeep = new Button();
        btnStop = new Button();
        lblExplain = new Label();
        lblColor = new Label();
        pnlSwatch = new Panel();
        btnCancel = new Button();
        btnAdd = new Button();
        pnlChoices.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(26, 22);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(140, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "New habit";
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(28, 84);
        lblName.Name = "lblName";
        lblName.Size = new Size(93, 23);
        lblName.TabIndex = 1;
        lblName.Tag = "muted";
        lblName.Text = "Habit name";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtName.Location = new Point(28, 110);
        txtName.MaxLength = 40;
        txtName.Name = "txtName";
        txtName.PlaceholderText = "e.g. Go to the gym";
        txtName.Size = new Size(404, 32);
        txtName.TabIndex = 2;
        txtName.TextChanged += txtName_TextChanged;
        // 
        // lblChoice
        // 
        inputName.Location = new Point(28, 110);
        inputName.Name = "inputName";
        inputName.Size = new Size(404, 46);
        inputName.TabIndex = 1;
        lblChoice.AutoSize = true;
        lblChoice.Location = new Point(28, 166);
        lblChoice.Name = "lblChoice";
        lblChoice.Size = new Size(185, 23);
        lblChoice.TabIndex = 3;
        lblChoice.Tag = "muted";
        lblChoice.Text = "What do you want to do?";
        // 
        // pnlChoices
        // 
        pnlChoices.Controls.Add(btnKeep);
        pnlChoices.Controls.Add(btnStop);
        pnlChoices.Location = new Point(28, 194);
        pnlChoices.Name = "pnlChoices";
        pnlChoices.Size = new Size(404, 92);
        pnlChoices.TabIndex = 4;
        // 
        // btnKeep
        // 
        btnKeep.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnKeep.Location = new Point(0, 0);
        btnKeep.Name = "btnKeep";
        btnKeep.Size = new Size(196, 92);
        btnKeep.TabIndex = 0;
        btnKeep.Text = "Keep doing it\r\ne.g. gym, reading";
        btnKeep.Click += btnKeep_Click;
        // 
        // btnStop
        // 
        btnStop.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnStop.Location = new Point(208, 0);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(196, 92);
        btnStop.TabIndex = 1;
        btnStop.Text = "Stop doing it\r\ne.g. smoking, snacking";
        btnStop.Click += btnStop_Click;
        // 
        // lblExplain
        // 
        lblExplain.Location = new Point(28, 300);
        lblExplain.Name = "lblExplain";
        lblExplain.Size = new Size(404, 52);
        lblExplain.TabIndex = 5;
        lblExplain.Tag = "muted";
        lblExplain.Text = "Choose one so we know what to track.";
        // 
        // lblColor
        // 
        lblColor.AutoSize = true;
        lblColor.Location = new Point(28, 372);
        lblColor.Name = "lblColor";
        lblColor.Size = new Size(139, 23);
        lblColor.TabIndex = 6;
        lblColor.Tag = "muted";
        lblColor.Text = "This habit's color";
        // 
        // pnlSwatch
        // 
        pnlSwatch.Location = new Point(176, 368);
        pnlSwatch.Name = "pnlSwatch";
        pnlSwatch.Size = new Size(28, 28);
        pnlSwatch.TabIndex = 7;
        pnlSwatch.Paint += pnlSwatch_Paint;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(204, 448);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(108, 46);
        btnCancel.TabIndex = 8;
        btnCancel.Text = "Cancel";
        // 
        // btnAdd
        // 
        btnAdd.DialogResult = DialogResult.OK;
        btnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnAdd.Location = new Point(320, 448);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(112, 46);
        btnAdd.TabIndex = 9;
        btnAdd.Tag = "primary";
        btnAdd.Text = "Add habit";
        // 
        // AddHabitForm
        // 
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 520);
        Controls.Add(lblTitle);
        Controls.Add(lblName);
        Controls.Add(inputName);
        Controls.Add(lblChoice);
        Controls.Add(pnlChoices);
        Controls.Add(lblExplain);
        Controls.Add(lblColor);
        Controls.Add(pnlSwatch);
        Controls.Add(btnCancel);
        Controls.Add(btnAdd);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddHabitForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add habit";
        pnlChoices.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private InputField inputName;
    private Label lblChoice;
    private Panel pnlChoices;
    private Button btnKeep;
    private Button btnStop;
    private Label lblExplain;
    private Label lblColor;
    private Panel pnlSwatch;
    private Button btnCancel;
    private Button btnAdd;
}
