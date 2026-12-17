#nullable disable
namespace HabitTrackerWinForms;

partial class AuthForm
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
        btnTheme = new ThemeToggleButton();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlTabs = new Panel();
        btnTabLogin = new Button();
        btnTabRegister = new Button();
        flowForm = new FlowLayoutPanel();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblConfirm = new Label();
        txtConfirm = new TextBox();
        btnSubmit = new Button();
        lblError = new Label();
        pnlTabs.SuspendLayout();
        flowForm.SuspendLayout();
        SuspendLayout();
        // 
        // btnTheme
        // 
        btnTheme.Location = new Point(270, 16);
        btnTheme.Name = "btnTheme";
        btnTheme.Size = new Size(150, 36);
        btnTheme.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(38, 72);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(240, 47);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Habit Tracker";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Location = new Point(42, 126);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(280, 23);
        lblSubtitle.TabIndex = 2;
        lblSubtitle.Tag = "muted";
        lblSubtitle.Text = "Build good habits. Quit the bad ones.";
        // 
        // pnlTabs
        // 
        pnlTabs.Controls.Add(btnTabLogin);
        pnlTabs.Controls.Add(btnTabRegister);
        pnlTabs.Location = new Point(40, 176);
        pnlTabs.Name = "pnlTabs";
        pnlTabs.Size = new Size(360, 44);
        pnlTabs.TabIndex = 3;
        // 
        // btnTabLogin
        // 
        btnTabLogin.Location = new Point(0, 0);
        btnTabLogin.Name = "btnTabLogin";
        btnTabLogin.Size = new Size(176, 44);
        btnTabLogin.TabIndex = 0;
        btnTabLogin.Text = "Log in";
        btnTabLogin.Click += btnTabLogin_Click;
        // 
        // btnTabRegister
        // 
        btnTabRegister.Location = new Point(184, 0);
        btnTabRegister.Name = "btnTabRegister";
        btnTabRegister.Size = new Size(176, 44);
        btnTabRegister.TabIndex = 1;
        btnTabRegister.Text = "Register";
        btnTabRegister.Click += btnTabRegister_Click;
        // 
        // flowForm
        // 
        flowForm.Controls.Add(lblUsername);
        flowForm.Controls.Add(txtUsername);
        flowForm.Controls.Add(lblPassword);
        flowForm.Controls.Add(txtPassword);
        flowForm.Controls.Add(lblConfirm);
        flowForm.Controls.Add(txtConfirm);
        flowForm.Controls.Add(lblError);
        flowForm.Controls.Add(btnSubmit);
        flowForm.FlowDirection = FlowDirection.TopDown;
        flowForm.Location = new Point(40, 244);
        flowForm.Name = "flowForm";
        flowForm.Size = new Size(360, 370);
        flowForm.TabIndex = 4;
        flowForm.WrapContents = false;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Margin = new Padding(0, 0, 0, 4);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(80, 23);
        lblUsername.TabIndex = 0;
        lblUsername.Tag = "muted";
        lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtUsername.Margin = new Padding(0, 0, 0, 16);
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "Enter your username";
        txtUsername.Size = new Size(360, 32);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Margin = new Padding(0, 0, 0, 4);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(76, 23);
        lblPassword.TabIndex = 2;
        lblPassword.Tag = "muted";
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtPassword.Margin = new Padding(0, 0, 0, 16);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.Size = new Size(360, 32);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblConfirm
        // 
        lblConfirm.AutoSize = true;
        lblConfirm.Margin = new Padding(0, 0, 0, 4);
        lblConfirm.Name = "lblConfirm";
        lblConfirm.Size = new Size(131, 23);
        lblConfirm.TabIndex = 4;
        lblConfirm.Tag = "muted";
        lblConfirm.Text = "Confirm password";
        // 
        // txtConfirm
        // 
        txtConfirm.BorderStyle = BorderStyle.FixedSingle;
        txtConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtConfirm.Margin = new Padding(0, 0, 0, 16);
        txtConfirm.Name = "txtConfirm";
        txtConfirm.PlaceholderText = "Re-enter your password";
        txtConfirm.Size = new Size(360, 32);
        txtConfirm.TabIndex = 5;
        txtConfirm.UseSystemPasswordChar = true;
        // 
        // btnSubmit
        // 
        btnSubmit.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnSubmit.Margin = new Padding(0, 10, 0, 0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(360, 48);
        btnSubmit.TabIndex = 7;
        btnSubmit.Tag = "primary";
        btnSubmit.Text = "Log in";
        btnSubmit.Click += btnSubmit_Click;
        // 
        // lblError
        // 
        lblError.Margin = new Padding(0);
        lblError.Name = "lblError";
        lblError.Size = new Size(360, 44);
        lblError.TabIndex = 6;
        lblError.Tag = "error";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AuthForm
        // 
        AcceptButton = btnSubmit;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(440, 640);
        Controls.Add(btnTheme);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(pnlTabs);
        Controls.Add(flowForm);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AuthForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Habit Tracker";
        pnlTabs.ResumeLayout(false);
        flowForm.ResumeLayout(false);
        flowForm.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private ThemeToggleButton btnTheme;
    private Label lblTitle;
    private Label lblSubtitle;
    private Panel pnlTabs;
    private Button btnTabLogin;
    private Button btnTabRegister;
    private FlowLayoutPanel flowForm;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblConfirm;
    private TextBox txtConfirm;
    private Button btnSubmit;
    private Label lblError;
}
