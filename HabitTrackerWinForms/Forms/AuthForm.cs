using HabitTracker;

namespace HabitTrackerWinForms;

public partial class AuthForm : ThemedForm
{
    private readonly AuthLogic _auth = new();
    private bool _registerMode;
    private readonly InputField _confirmField;

    public AuthForm()
    {
        InitializeComponent();
        InputField.ReplaceIn(txtUsername, new Size(360, 46));
        InputField.ReplaceIn(txtPassword, new Size(360, 46));
        _confirmField = InputField.ReplaceIn(txtConfirm, new Size(360, 46));
        SetMode(false);
    }

    private void btnTabLogin_Click(object? sender, EventArgs e) => SetMode(false);

    private void btnTabRegister_Click(object? sender, EventArgs e) => SetMode(true);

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

        OpenMain(result.Username!);
    }

    private void SetMode(bool register)
    {
        _registerMode = register;
        lblConfirm.Visible = register;
        txtConfirm.Visible = register;
        _confirmField.Visible = register;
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
                txtPassword.Clear();
                txtConfirm.Clear();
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
