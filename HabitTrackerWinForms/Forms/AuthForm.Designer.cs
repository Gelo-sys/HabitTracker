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
        lblUsername = new Label();
        txtUsername = new TextBox();
        inputUsername = new InputField(txtUsername);
        lblPassword = new Label();
        txtPassword = new TextBox();
        inputPassword = new InputField(txtPassword);
        chkShowPassword = new CheckBox();
        chkRemember = new CheckBox();
        pnlConfirm = new Panel();
        lblConfirm = new Label();
        txtConfirm = new TextBox();
        inputConfirm = new InputField(txtConfirm);
        lblError = new Label();
        btnSubmit = new Button();
        pnlTabs.SuspendLayout();
        pnlConfirm.SuspendLayout();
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
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(38, 66);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(360, 56);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Habit Tracker";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = false;
        lblSubtitle.Location = new Point(42, 126);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(360, 28);
        lblSubtitle.TabIndex = 2;
        lblSubtitle.Tag = "muted";
        lblSubtitle.Text = "Build good habits. Quit the bad ones.";
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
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
        btnTabLogin.UseVisualStyleBackColor = true;
        btnTabLogin.Click += btnTabLogin_Click;
        //
        // btnTabRegister
        //
        btnTabRegister.Location = new Point(184, 0);
        btnTabRegister.Name = "btnTabRegister";
        btnTabRegister.Size = new Size(176, 44);
        btnTabRegister.TabIndex = 1;
        btnTabRegister.Text = "Register";
        btnTabRegister.UseVisualStyleBackColor = true;
        btnTabRegister.Click += btnTabRegister_Click;
        //
        // lblUsername
        //
        lblUsername.AutoSize = false;
        lblUsername.Location = new Point(40, 240);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(360, 24);
        lblUsername.TabIndex = 4;
        lblUsername.Tag = "muted";
        lblUsername.Text = "Username";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtUsername
        //
        txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "Enter your username";
        txtUsername.TabIndex = 5;
        //
        // inputUsername
        //
        inputUsername.Location = new Point(40, 268);
        inputUsername.Name = "inputUsername";
        inputUsername.Size = new Size(360, 46);
        inputUsername.TabIndex = 5;
        //
        // lblPassword
        //
        lblPassword.AutoSize = false;
        lblPassword.Location = new Point(40, 326);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(360, 24);
        lblPassword.TabIndex = 6;
        lblPassword.Tag = "muted";
        lblPassword.Text = "Password";
        lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtPassword
        //
        txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.TabIndex = 7;
        txtPassword.UseSystemPasswordChar = true;
        //
        // inputPassword
        //
        inputPassword.Location = new Point(40, 354);
        inputPassword.Name = "inputPassword";
        inputPassword.Size = new Size(360, 46);
        inputPassword.TabIndex = 7;
        //
        // chkShowPassword
        //
        chkShowPassword.Location = new Point(40, 406);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(160, 24);
        chkShowPassword.TabIndex = 8;
        chkShowPassword.Text = "Show password";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        //
        // chkRemember
        //
        chkRemember.Location = new Point(210, 406);
        chkRemember.Name = "chkRemember";
        chkRemember.Size = new Size(190, 24);
        chkRemember.TabIndex = 9;
        chkRemember.Text = "Remember me";
        chkRemember.UseVisualStyleBackColor = true;
        //
        // pnlConfirm (register-only confirm field)
        //
        pnlConfirm.Controls.Add(lblConfirm);
        pnlConfirm.Controls.Add(inputConfirm);
        pnlConfirm.Location = new Point(40, 440);
        pnlConfirm.Name = "pnlConfirm";
        pnlConfirm.Size = new Size(360, 72);
        pnlConfirm.TabIndex = 10;
        //
        // lblConfirm
        //
        lblConfirm.AutoSize = false;
        lblConfirm.Location = new Point(0, 0);
        lblConfirm.Name = "lblConfirm";
        lblConfirm.Size = new Size(360, 24);
        lblConfirm.TabIndex = 0;
        lblConfirm.Tag = "muted";
        lblConfirm.Text = "Confirm password";
        lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtConfirm
        //
        txtConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtConfirm.Name = "txtConfirm";
        txtConfirm.PlaceholderText = "Re-enter your password";
        txtConfirm.TabIndex = 11;
        txtConfirm.UseSystemPasswordChar = true;
        //
        // inputConfirm
        //
        inputConfirm.Location = new Point(0, 26);
        inputConfirm.Name = "inputConfirm";
        inputConfirm.Size = new Size(360, 46);
        inputConfirm.TabIndex = 0;
        //
        // lblError
        //
        lblError.AutoSize = false;
        lblError.Location = new Point(40, 520);
        lblError.Name = "lblError";
        lblError.Size = new Size(360, 36);
        lblError.TabIndex = 12;
        lblError.Tag = "error";
        lblError.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnSubmit
        //
        btnSubmit.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnSubmit.Location = new Point(40, 562);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(360, 48);
        btnSubmit.TabIndex = 13;
        btnSubmit.Tag = "primary";
        btnSubmit.Text = "Log in";
        btnSubmit.UseVisualStyleBackColor = true;
        btnSubmit.Click += btnSubmit_Click;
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
        Controls.Add(lblUsername);
        Controls.Add(inputUsername);
        Controls.Add(lblPassword);
        Controls.Add(inputPassword);
        Controls.Add(chkShowPassword);
        Controls.Add(chkRemember);
        Controls.Add(pnlConfirm);
        Controls.Add(lblError);
        Controls.Add(btnSubmit);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AuthForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Habit Tracker";
        pnlTabs.ResumeLayout(false);
        pnlConfirm.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private ThemeToggleButton btnTheme;
    private Label lblTitle;
    private Label lblSubtitle;
    private Panel pnlTabs;
    private Button btnTabLogin;
    private Button btnTabRegister;
    private Label lblUsername;
    private TextBox txtUsername;
    private InputField inputUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private InputField inputPassword;
    private CheckBox chkShowPassword;
    private CheckBox chkRemember;
    private Panel pnlConfirm;
    private Label lblConfirm;
    private TextBox txtConfirm;
    private InputField inputConfirm;
    private Label lblError;
    private Button btnSubmit;
}
