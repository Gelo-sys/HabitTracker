using HabitTracker;

namespace HabitTrackerWinForms;

public partial class AuthForm : ThemedForm
{
    private readonly AuthLogic _auth = new();
    private bool _registerMode;

    public AuthForm()
    {
        InitializeComponent();
        LoadRemembered();
        SetMode(false);
    }

    private void LoadRemembered()
    {
        RememberedCredentials? saved = RememberedLogin.Load();
        txtUsername.Text = saved?.Username ?? "";
        txtPassword.Text = saved?.Password ?? "";
        chkRemember.Checked = saved != null;
    }

    private void btnTabLogin_Click(object? sender, EventArgs e) => SetMode(false);

    private void btnTabRegister_Click(object? sender, EventArgs e) => SetMode(true);

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        bool show = chkShowPassword.Checked;
        txtPassword.UseSystemPasswordChar = !show;
        txtConfirm.UseSystemPasswordChar = !show;
    }

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        var result = _registerMode
            ? _auth.Register(txtUsername.Text, txtPassword.Text, txtConfirm.Text)
            : _auth.Login(txtUsername.Text, txtPassword.Text);

        if (!result.Success)
        {
            lblError.Text = result.Message;
            return;
        }

        if (chkRemember.Checked)
        {
            RememberedLogin.Save(result.Username!, txtPassword.Text);
        }
        else
        {
            RememberedLogin.Clear();
        }

        OpenMain(result.Username!);
    }

    private void SetMode(bool register)
    {
        _registerMode = register;
        pnlConfirm.Visible = register;
        btnSubmit.Text = register ? "Create account" : "Log in";
        lblError.Text = "";

        btnTabLogin.Tag = register ? null : "primary";
        btnTabRegister.Tag = register ? "primary" : null;
        Theme.Apply(pnlTabs);
    }

    private void OpenMain(string username)
    {
        var main = new MainForm(username);
        main.FormClosed += (_, _) =>
        {
            if (main.LoggedOut)
            {
                txtConfirm.Clear();
                LoadRemembered();
                SetMode(false);
                Show();
            }
            else
            {
                Close();
            }
        };
        Hide();
        main.Show();
    }
}
