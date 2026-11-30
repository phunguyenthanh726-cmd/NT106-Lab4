namespace Bai7
{
    partial class LoginForm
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
            titleLabel = new Label();
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            loginButton = new Button();
            registerButton = new Button();
            statusLabel = new Label();
            SuspendLayout();
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            titleLabel.ForeColor = Color.FromArgb(36, 91, 72);
            titleLabel.Location = new Point(64, 36);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(348, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "HÔM NAY ĂN GÌ?";
            //
            // usernameLabel
            //
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(52, 110);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(93, 15);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Tên đăng nhập";
            //
            // usernameTextBox
            //
            usernameTextBox.Location = new Point(52, 132);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(360, 23);
            usernameTextBox.TabIndex = 2;
            //
            // passwordLabel
            //
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(52, 176);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(57, 15);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Mật khẩu";
            //
            // passwordTextBox
            //
            passwordTextBox.Location = new Point(52, 198);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(360, 23);
            passwordTextBox.TabIndex = 4;
            passwordTextBox.UseSystemPasswordChar = true;
            //
            // showPasswordCheckBox
            //
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(52, 234);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(98, 19);
            showPasswordCheckBox.TabIndex = 5;
            showPasswordCheckBox.Text = "Hiện mật khẩu";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            showPasswordCheckBox.CheckedChanged += showPasswordCheckBox_CheckedChanged;
            //
            // loginButton
            //
            loginButton.BackColor = Color.FromArgb(36, 125, 91);
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(52, 275);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(360, 40);
            loginButton.TabIndex = 6;
            loginButton.Text = "Đăng nhập";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            //
            // registerButton
            //
            registerButton.Location = new Point(52, 327);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(360, 36);
            registerButton.TabIndex = 7;
            registerButton.Text = "Đăng ký";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            //
            // statusLabel
            //
            statusLabel.ForeColor = Color.FromArgb(160, 45, 45);
            statusLabel.Location = new Point(52, 378);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(360, 48);
            statusLabel.TabIndex = 8;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // LoginForm
            //
            AcceptButton = loginButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(464, 460);
            Controls.Add(statusLabel);
            Controls.Add(registerButton);
            Controls.Add(loginButton);
            Controls.Add(showPasswordCheckBox);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(usernameTextBox);
            Controls.Add(usernameLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Hôm nay ăn gì?";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label usernameLabel;
        private TextBox usernameTextBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private CheckBox showPasswordCheckBox;
        private Button loginButton;
        private Button registerButton;
        private Label statusLabel;
    }
}
