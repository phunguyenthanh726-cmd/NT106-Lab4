namespace Bai7
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Label statusLabel;
        private Button logoutButton;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            statusLabel = new Label();
            logoutButton = new Button();
            SuspendLayout();
            //
            // statusLabel
            //
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            statusLabel.Location = new Point(32, 36);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(185, 20);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "Trạng thái: Đã đăng nhập";
            //
            // logoutButton
            //
            logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutButton.Location = new Point(660, 28);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(108, 36);
            logoutButton.TabIndex = 1;
            logoutButton.Text = "Đăng xuất";
            logoutButton.UseVisualStyleBackColor = true;
            logoutButton.Click += logoutButton_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(logoutButton);
            Controls.Add(statusLabel);
            MinimumSize = new Size(500, 300);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hôm nay ăn gì?";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
