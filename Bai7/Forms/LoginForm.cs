using System.Net.Http;
using System.Text.Json;
using Bai7.Services;

namespace Bai7
{
    public partial class LoginForm : Form
    {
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

            try
            {
                await AuthService.LoginAsync(username, password);
                Hide();

                using var mainForm = new MainForm();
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
            finally
            {
                if (!IsDisposed)
                {
                    loginButton.Enabled = true;
                    registerButton.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }
    }
}
