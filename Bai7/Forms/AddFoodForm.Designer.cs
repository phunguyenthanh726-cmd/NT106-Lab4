namespace Bai7
{
    partial class AddFoodForm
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            priceLabel = new Label();
            priceTextBox = new TextBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
            imageUrlLabel = new Label();
            imageUrlTextBox = new TextBox();
            saveButton = new Button();
            statusLabel = new Label();
            SuspendLayout();
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
            titleLabel.ForeColor = Color.FromArgb(36, 91, 72);
            titleLabel.Location = new Point(24, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(194, 31);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Thêm món ăn";
            //
            // nameLabel
            //
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(28, 73);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(66, 15);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Tên món ăn";
            //
            // nameTextBox
            //
            nameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nameTextBox.Location = new Point(28, 94);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(424, 23);
            nameTextBox.TabIndex = 2;
            //
            // descriptionLabel
            //
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(28, 132);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(40, 15);
            descriptionLabel.TabIndex = 3;
            descriptionLabel.Text = "Mô tả";
            //
            // descriptionTextBox
            //
            descriptionTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            descriptionTextBox.Location = new Point(28, 153);
            descriptionTextBox.Multiline = true;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(424, 58);
            descriptionTextBox.TabIndex = 4;
            //
            // priceLabel
            //
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(28, 226);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(25, 15);
            priceLabel.TabIndex = 5;
            priceLabel.Text = "Giá";
            //
            // priceTextBox
            //
            priceTextBox.Location = new Point(28, 247);
            priceTextBox.Name = "priceTextBox";
            priceTextBox.Size = new Size(184, 23);
            priceTextBox.TabIndex = 6;
            priceTextBox.Text = "0";
            //
            // addressLabel
            //
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(238, 226);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(39, 15);
            addressLabel.TabIndex = 7;
            addressLabel.Text = "Địa chỉ";
            //
            // addressTextBox
            //
            addressTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressTextBox.Location = new Point(238, 247);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(214, 23);
            addressTextBox.TabIndex = 8;
            //
            // imageUrlLabel
            //
            imageUrlLabel.AutoSize = true;
            imageUrlLabel.Location = new Point(28, 289);
            imageUrlLabel.Name = "imageUrlLabel";
            imageUrlLabel.Size = new Size(88, 15);
            imageUrlLabel.TabIndex = 9;
            imageUrlLabel.Text = "Đường dẫn ảnh";
            //
            // imageUrlTextBox
            //
            imageUrlTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            imageUrlTextBox.Location = new Point(28, 310);
            imageUrlTextBox.Name = "imageUrlTextBox";
            imageUrlTextBox.Size = new Size(424, 23);
            imageUrlTextBox.TabIndex = 10;
            //
            // saveButton
            //
            saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            saveButton.BackColor = Color.FromArgb(36, 125, 91);
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(328, 390);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(124, 38);
            saveButton.TabIndex = 11;
            saveButton.Text = "Lưu món ăn";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += saveButton_Click;
            //
            // statusLabel
            //
            statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.ForeColor = Color.FromArgb(160, 45, 45);
            statusLabel.Location = new Point(28, 350);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(424, 30);
            statusLabel.TabIndex = 12;
            //
            // AddFoodForm
            //
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(480, 450);
            Controls.Add(statusLabel);
            Controls.Add(saveButton);
            Controls.Add(imageUrlTextBox);
            Controls.Add(imageUrlLabel);
            Controls.Add(addressTextBox);
            Controls.Add(addressLabel);
            Controls.Add(priceTextBox);
            Controls.Add(priceLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            Controls.Add(titleLabel);
            MinimumSize = new Size(496, 489);
            Name = "AddFoodForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm món ăn";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Label priceLabel;
        private TextBox priceTextBox;
        private Label addressLabel;
        private TextBox addressTextBox;
        private Label imageUrlLabel;
        private TextBox imageUrlTextBox;
        private Button saveButton;
        private Label statusLabel;
    }
}
