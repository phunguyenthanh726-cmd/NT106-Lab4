namespace Bai7
{
    partial class RegisterForm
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
            registerButton = new Button();
            statusLabel = new Label();
            SuspendLayout();
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            titleLabel.Location = new Point(32, 28);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(235, 30);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Đăng ký tài khoản";
            //
            // usernameLabel
            //
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(34, 91);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(93, 15);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Tên đăng nhập";
            //
            // usernameTextBox
            //
            usernameTextBox.Location = new Point(34, 113);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(330, 23);
            usernameTextBox.TabIndex = 2;
            //
            // passwordLabel
            //
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(34, 157);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(57, 15);
            passwordLabel.TabIndex = 3;
            passwordLabel.Text = "Mật khẩu";
            //
            // passwordTextBox
            //
            passwordTextBox.Location = new Point(34, 179);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(330, 23);
            passwordTextBox.TabIndex = 4;
            passwordTextBox.UseSystemPasswordChar = true;
            //
            // registerButton
            //
            registerButton.Location = new Point(34, 226);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(330, 38);
            registerButton.TabIndex = 5;
            registerButton.Text = "Đăng ký";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click;
            //
            // statusLabel
            //
            statusLabel.ForeColor = Color.FromArgb(160, 45, 45);
            statusLabel.Location = new Point(34, 278);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(330, 58);
            statusLabel.TabIndex = 6;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // RegisterForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 360);
            Controls.Add(statusLabel);
            Controls.Add(registerButton);
            Controls.Add(passwordTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(usernameTextBox);
            Controls.Add(usernameLabel);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label usernameLabel;
        private TextBox usernameTextBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Button registerButton;
        private Label statusLabel;
    }
}
