using Bai7.Services;

namespace Bai7
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            statusLabel.Text = AuthService.IsAuthenticated
                ? "Trạng thái: Đã đăng nhập"
                : "Trạng thái: Chưa đăng nhập";
        }

        private void logoutButton_Click(object? sender, EventArgs e)
        {
            AuthService.Logout();
            DialogResult = DialogResult.Retry;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.Retry)
            {
                AuthService.Logout();
            }

            base.OnFormClosed(e);
        }
    }
}
