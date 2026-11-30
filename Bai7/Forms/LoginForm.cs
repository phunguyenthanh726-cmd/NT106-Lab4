using System.Net.Http;
using System.Text.Json;
using Bai7.Services;

namespace Bai7
{
    public partial class LoginForm : Form
    {
        private CancellationTokenSource? _loginCancellation;
        private bool _isClosing;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void showPasswordCheckBox_CheckedChanged(object? sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private void registerButton_Click(object? sender, EventArgs e)
        {
            using var registerForm = new RegisterForm();
            registerForm.ShowDialog(this);
        }

        private async void loginButton_Click(object? sender, EventArgs e)
        {
            if (_isClosing)
            {
                return;
            }

            var username = usernameTextBox.Text.Trim();
            var password = passwordTextBox.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                statusLabel.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            loginButton.Enabled = false;
            registerButton.Enabled = false;
            statusLabel.Text = "Đang đăng nhập...";
            UseWaitCursor = true;
            using var cancellation = new CancellationTokenSource();
            _loginCancellation = cancellation;

            try
            {
                await AuthService.LoginAsync(username, password, cancellation.Token);
                if (_isClosing)
                {
                    AuthService.Logout();
                    return;
                }

                Hide();

                using var mainForm = new MainForm(null, username, false);
                var result = mainForm.ShowDialog(this);
                if (result == DialogResult.Retry)
                {
                    passwordTextBox.Clear();
                    statusLabel.Text = "Đã đăng xuất. Vui lòng đăng nhập lại.";
                    Show();
                    Activate();
                }
                else
                {
                    AuthService.Logout();
                    Close();
                }
            }
            catch (TimeoutException)
            {
                statusLabel.Text = "Máy chủ phản hồi quá lâu. Vui lòng thử lại.";
            }
            catch (HttpRequestException exception)
            {
                statusLabel.Text = AuthService.GetLoginErrorMessage(exception);
            }
            catch (JsonException)
            {
                statusLabel.Text = "Máy chủ trả về dữ liệu đăng nhập không hợp lệ.";
            }
            catch (ArgumentException exception)
            {
                statusLabel.Text = exception.Message;
            }
            catch (OperationCanceledException) when (_isClosing)
            {
                AuthService.Logout();
            }
            finally
            {
                if (ReferenceEquals(_loginCancellation, cancellation))
                {
                    _loginCancellation = null;
                }

                if (!IsDisposed && !_isClosing)
                {
                    loginButton.Enabled = true;
                    registerButton.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _isClosing = true;
            _loginCancellation?.Cancel();
            base.OnFormClosing(e);
        }
    }
}
