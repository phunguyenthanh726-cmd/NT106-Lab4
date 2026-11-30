using Bai7.Models;

namespace Bai7
{
    public partial class AddFoodForm : Form
    {
        public AddFoodForm()
        {
            InitializeComponent();
        }

        public FoodItem? Food { get; private set; }

        private void saveButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                statusLabel.Text = "Vui lòng nhập tên món ăn.";
                nameTextBox.Focus();
                return;
            }

            if (!decimal.TryParse(priceTextBox.Text, out var price) || price < 0)
            {
                statusLabel.Text = "Giá phải là số không âm.";
                priceTextBox.Focus();
                return;
            }

            var imageUrl = imageUrlTextBox.Text.Trim();
            if (imageUrl.Length > 0
                && (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var imageUri)
                    || string.IsNullOrWhiteSpace(imageUri.Host)
                    || (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps)))
            {
                statusLabel.Text = "Đường dẫn ảnh phải bắt đầu bằng http:// hoặc https://.";
                imageUrlTextBox.Focus();
                return;
            }

            Food = new FoodItem
            {
                Name = nameTextBox.Text.Trim(),
                Description = descriptionTextBox.Text.Trim(),
                Price = price,
                Address = addressTextBox.Text.Trim(),
                ImageUrl = imageUrl
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
