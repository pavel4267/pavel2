using NotesSync.Controllers;
using NotesSync.Services;

namespace NotesSync.Forms
{
    /// <summary>Окно авторизации пользователя.</summary>
    public class LoginForm : Form
    {
        private readonly TextBox _loginBox = new();
        private readonly TextBox _passwordBox = new();
        private readonly Label _errorLabel = new();

        public AuthController AuthController { get; }

        public LoginForm(DataService dataService)
        {
            AuthController = new AuthController(dataService);
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Облачные заметки — Вход";
            ClientSize = new Size(380, 280);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            var title = new Label
            {
                Text = "Облачные заметки",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 20),
                Size = new Size(340, 36)
            };

            var loginLabel = new Label { Text = "Логин:", Location = new Point(40, 80), AutoSize = true };
            _loginBox.Location = new Point(40, 100);
            _loginBox.Size = new Size(300, 27);
            _loginBox.Text = "admin";

            var passLabel = new Label { Text = "Пароль:", Location = new Point(40, 135), AutoSize = true };
            _passwordBox.Location = new Point(40, 155);
            _passwordBox.Size = new Size(300, 27);
            _passwordBox.UseSystemPasswordChar = true;
            _passwordBox.Text = "admin";

            _errorLabel.ForeColor = Color.Red;
            _errorLabel.Location = new Point(40, 188);
            _errorLabel.Size = new Size(300, 20);
            _errorLabel.Text = string.Empty;

            var loginButton = new Button
            {
                Text = "Войти",
                Location = new Point(40, 215),
                Size = new Size(145, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            loginButton.Click += OnLogin;

            var cancelButton = new Button
            {
                Text = "Отмена",
                Location = new Point(195, 215),
                Size = new Size(145, 35)
            };
            cancelButton.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            AcceptButton = loginButton;
            Controls.AddRange(new Control[]
            {
                title, loginLabel, _loginBox, passLabel, _passwordBox,
                _errorLabel, loginButton, cancelButton
            });
        }

        private void OnLogin(object sender, EventArgs e)
        {
            if (AuthController.Login(_loginBox.Text.Trim(), _passwordBox.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _errorLabel.Text = "Неверный логин или пароль.";
                _passwordBox.SelectAll();
                _passwordBox.Focus();
            }
        }
    }
}
