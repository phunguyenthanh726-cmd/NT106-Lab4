namespace Bai7
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void registerButton_Click(object? sender, EventArgs e)
        {
            statusLabel.Text = "Chức năng đăng ký chưa kết nối API vì endpoint và dữ liệu gửi chưa được xác minh.";
        }
    }
}
