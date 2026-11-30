using System.Globalization;
using System.Text.Json;
using Bai7.Models;
using Bai7.Services;

namespace Bai7
{
    public partial class MainForm : Form
    {
        private const int PageSize = 5;
        private readonly IFoodService? _foodService;
        private readonly bool _isDemo;
        private readonly int[] _currentPages = [1, 1];
        private readonly int[] _totalPages = [1, 1];
        private readonly int?[] _selectedFoodIds = [null, null];
        private readonly int[] _lastSuccessfulPages = [1, 1];
        private bool _initialLoadComplete;
        private bool _suppressTabChangeLoad;

        public MainForm() : this(null, null, false)
        {
        }

        public MainForm(IFoodService? foodService, string? username, bool isDemo)
        {
            InitializeComponent();
            _foodService = foodService;
            _isDemo = isDemo;
            userLabel.Text = isDemo
                ? "Tài khoản demo  |  DEMO - CHƯA KẾT NỐI SERVER"
                : $"Đang đăng nhập: {username ?? "Tài khoản"}";
            userLabel.ForeColor = isDemo ? Color.FromArgb(176, 105, 20) : Color.FromArgb(70, 85, 78);
            statusLabel.Text = isDemo
                ? "Dữ liệu minh họa chỉ tồn tại trong bộ nhớ của ứng dụng."
                : "Chưa kết nối dịch vụ món ăn: endpoint API chưa được xác minh.";
            SetBusy(false);

            foodTabs.SelectedIndexChanged += foodTabs_SelectedIndexChanged;
            communityList.SizeChanged += foodList_SizeChanged;
            myFoodsList.SizeChanged += foodList_SizeChanged;
            Shown += async (_, _) => await LoadCurrentPageAsync();
        }

        private async void foodTabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_initialLoadComplete && !_suppressTabChangeLoad)
            {
                await LoadCurrentPageAsync(resetPage: true);
            }
        }

        private async void communityPreviousButton_Click(object? sender, EventArgs e)
        {
            await ChangePageAsync(0, -1);
        }

        private async void communityNextButton_Click(object? sender, EventArgs e)
        {
            await ChangePageAsync(0, 1);
        }

        private async void myPreviousButton_Click(object? sender, EventArgs e)
        {
            await ChangePageAsync(1, -1);
        }

        private async void myNextButton_Click(object? sender, EventArgs e)
        {
            await ChangePageAsync(1, 1);
        }

        private async void communityRandomButton_Click(object? sender, EventArgs e)
        {
            await ShowRandomFoodAsync(false);
        }

        private async void myRandomButton_Click(object? sender, EventArgs e)
        {
            await ShowRandomFoodAsync(true);
        }

        private async void addFoodButton_Click(object? sender, EventArgs e)
        {
            if (_foodService is null)
            {
                SetStatus("Chưa thể thêm món ăn: dịch vụ API chưa được triển khai vì tài liệu endpoint chưa xác minh.", true);
                return;
            }

            using var form = new AddFoodForm();
            if (form.ShowDialog(this) != DialogResult.OK || form.Food is null)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await _foodService.AddFoodAsync(form.Food);
                _currentPages[1] = 1;
                _lastSuccessfulPages[1] = 1;
                _selectedFoodIds[1] = null;
                _suppressTabChangeLoad = true;
                myFoodsTab.Select();
                _suppressTabChangeLoad = false;
                var refreshed = await LoadPageAsync(1);
                if (refreshed)
                {
                    SetStatus("Đã thêm món ăn.");
                }
                else
                {
                    SetStatus($"Đã thêm món ăn nhưng không thể làm mới danh sách. {statusLabel.Text}", true);
                }
            }
            catch (Exception exception) when (IsExpectedServiceError(exception))
            {
                SetStatus($"Không thể thêm món ăn: {exception.Message}", true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void deleteFoodButton_Click(object? sender, EventArgs e)
        {
            var selectedId = _selectedFoodIds[1];
            if (selectedId is null)
            {
                SetStatus("Hãy chọn món ăn cá nhân cần xóa.", true);
                return;
            }

            await DeleteFoodByIdAsync(selectedId.Value);
        }

        private async Task DeleteFoodByIdAsync(int foodId)
        {
            if (_foodService is null)
            {
                SetStatus("Chưa kết nối dịch vụ món ăn.", true);
                return;
            }

            var confirm = MessageBox.Show(
                this,
                "Bạn có chắc muốn xóa món ăn đã chọn?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await _foodService.DeleteFoodAsync(foodId);
                _currentPages[1] = 1;
                _lastSuccessfulPages[1] = 1;
                _selectedFoodIds[1] = null;
                var refreshed = await LoadPageAsync(1);
                if (refreshed)
                {
                    SetStatus("Đã xóa món ăn.");
                }
                else
                {
                    SetStatus($"Đã xóa món ăn nhưng không thể làm mới danh sách. {statusLabel.Text}", true);
                }
            }
            catch (Exception exception) when (IsExpectedServiceError(exception))
            {
                SetStatus($"Không thể xóa món ăn: {exception.Message}", true);
            }
            finally
            {
                SetBusy(false);
            }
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

        private async Task ChangePageAsync(int tabIndex, int offset)
        {
            var targetPage = (long)_currentPages[tabIndex] + offset;
            if (targetPage < 1 || targetPage > _totalPages[tabIndex])
            {
                return;
            }

            _currentPages[tabIndex] = (int)targetPage;
            await LoadPageAsync(tabIndex);
        }

        private async Task LoadCurrentPageAsync(bool resetPage = false)
        {
            _initialLoadComplete = true;
            var tabIndex = foodTabs.SelectedIndex is 0 or 1 ? foodTabs.SelectedIndex : 0;
            if (resetPage)
            {
                _currentPages[tabIndex] = 1;
                _lastSuccessfulPages[tabIndex] = 1;
                _selectedFoodIds[tabIndex] = null;
            }

            await LoadPageAsync(tabIndex);
        }

        private async Task<bool> LoadPageAsync(int tabIndex)
        {
            if (_foodService is null)
            {
                RenderFoods(tabIndex, Array.Empty<FoodItem>());
                UpdatePageControls(tabIndex);
                SetStatus("Chưa kết nối dịch vụ món ăn. Không có dữ liệu giả trong chế độ API.", true);
                return false;
            }

            SetBusy(true);
            _selectedFoodIds[tabIndex] = null;
            try
            {
                var result = tabIndex == 0
                    ? await _foodService.GetCommunityFoodsAsync(_currentPages[0], PageSize)
                    : await _foodService.GetMyFoodsAsync(_currentPages[1], PageSize);
                _currentPages[tabIndex] = result.Page;
                _lastSuccessfulPages[tabIndex] = result.Page;
                _totalPages[tabIndex] = result.TotalPages;
                RenderFoods(tabIndex, result.Items);
                UpdatePageControls(tabIndex);
                SetStatus(_isDemo
                    ? "Đang xem dữ liệu demo trong bộ nhớ."
                    : "Đã tải danh sách món ăn.");
                return true;
            }
            catch (Exception exception) when (IsExpectedServiceError(exception))
            {
                _currentPages[tabIndex] = Math.Min(_lastSuccessfulPages[tabIndex], _totalPages[tabIndex]);
                UpdatePageControls(tabIndex);
                RenderFoods(tabIndex, Array.Empty<FoodItem>());
                SetStatus($"Không thể tải danh sách món ăn: {exception.Message}", true);
                return false;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task ShowRandomFoodAsync(bool personal)
        {
            if (_foodService is null)
            {
                SetStatus("Chưa thể chọn món ngẫu nhiên: dịch vụ API chưa được kết nối.", true);
                return;
            }

            SetBusy(true);
            try
            {
                var food = personal
                    ? await _foodService.GetRandomMyFoodAsync()
                    : await _foodService.GetRandomCommunityFoodAsync();
                if (food is null)
                {
                    SetStatus("Chưa có món ăn phù hợp để chọn.", true);
                    return;
                }

                MessageBox.Show(this, FormatFoodDetails(food), "Món ăn được chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetStatus($"Món được chọn: {food.Name}");
            }
            catch (Exception exception) when (IsExpectedServiceError(exception))
            {
                SetStatus($"Không thể chọn món ăn: {exception.Message}", true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void RenderFoods(int tabIndex, IReadOnlyList<FoodItem> foods)
        {
            var list = tabIndex == 0 ? communityList : myFoodsList;
            var emptyLabel = tabIndex == 0 ? communityEmptyLabel : myEmptyLabel;
            list.SuspendLayout();
            var oldCards = list.Controls.Cast<Control>()
                .Where(control => control != emptyLabel)
                .ToArray();
            list.Controls.Clear();
            foreach (var oldCard in oldCards)
            {
                oldCard.Dispose();
            }

            if (foods.Count == 0)
            {
                emptyLabel.Text = tabIndex == 0
                    ? "Chưa có món ăn cộng đồng."
                    : "Bạn chưa đóng góp món ăn nào.";
                emptyLabel.Visible = true;
                list.Controls.Add(emptyLabel);
            }
            else
            {
                emptyLabel.Visible = false;
                foreach (var food in foods)
                {
                    list.Controls.Add(CreateFoodCard(food, tabIndex));
                }
            }

            list.ResumeLayout();
            UpdateDeleteButton();
        }

        private Control CreateFoodCard(FoodItem food, int tabIndex)
        {
            var selected = _selectedFoodIds[tabIndex] == food.Id;
            var card = new Panel
            {
                BackColor = selected ? Color.FromArgb(226, 242, 233) : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Height = tabIndex == 1 ? 144 : 116,
                Margin = new Padding(2, 2, 2, 8),
                Padding = new Padding(10),
                Width = Math.Max(340, (tabIndex == 0 ? communityList : myFoodsList).ClientSize.Width - 30),
                Tag = food.Id,
                Cursor = Cursors.Hand
            };
            var image = new PictureBox
            {
                BackColor = Color.FromArgb(231, 239, 234),
                Location = new Point(10, 10),
                Size = new Size(94, 92),
                SizeMode = PictureBoxSizeMode.Zoom,
                Tag = food.Id
            };
            if (Uri.TryCreate(food.ImageUrl, UriKind.Absolute, out var imageUri)
                && (imageUri.Scheme == Uri.UriSchemeHttp || imageUri.Scheme == Uri.UriSchemeHttps))
            {
                image.LoadCompleted += (_, eventArgs) =>
                {
                    if (eventArgs.Error is not null && !image.IsDisposed)
                    {
                        image.Image = null;
                    }
                };
                try
                {
                    image.LoadAsync(imageUri.AbsoluteUri);
                }
                catch (Exception exception) when (
                    exception is ArgumentException
                    or InvalidOperationException
                    or System.Runtime.InteropServices.ExternalException)
                {
                    image.Image = null;
                }
            }

            var nameLabel = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(36, 91, 72),
                Location = new Point(118, 9),
                Size = new Size(Math.Max(180, card.Width - 145), 23),
                Text = food.Name,
                Tag = food.Id
            };
            var descriptionLabel = new Label
            {
                AutoEllipsis = true,
                ForeColor = Color.FromArgb(75, 85, 80),
                Location = new Point(118, 34),
                Size = new Size(Math.Max(180, card.Width - 145), 34),
                Text = string.IsNullOrWhiteSpace(food.Description) ? "Chưa có mô tả" : food.Description,
                Tag = food.Id
            };
            var detailsLabel = new Label
            {
                AutoEllipsis = true,
                ForeColor = Color.FromArgb(96, 107, 101),
                Location = new Point(118, 73),
                Size = new Size(Math.Max(180, card.Width - 145), 23),
                Text = $"{food.Price.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))} đ   ·   {food.Address}   ·   Đóng góp: {food.ContributorName}",
                Tag = food.Id
            };
            card.Controls.Add(image);
            card.Controls.Add(nameLabel);
            card.Controls.Add(descriptionLabel);
            card.Controls.Add(detailsLabel);
            if (tabIndex == 1)
            {
                var deleteCardButton = new Button
                {
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = Color.FromArgb(179, 61, 55),
                    Enabled = _foodService is not null,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Location = new Point(card.Width - 126, 104),
                    Name = $"deleteFoodButton_{food.Id}",
                    Size = new Size(112, 28),
                    Tag = food.Id,
                    Text = "Xóa món ăn",
                    UseVisualStyleBackColor = false
                };
                deleteCardButton.Click += async (_, _) =>
                {
                    SelectFood(1, food.Id);
                    await DeleteFoodByIdAsync(food.Id);
                };
                card.Controls.Add(deleteCardButton);
            }

            card.Click += (_, _) => SelectFood(tabIndex, food.Id);
            image.Click += (_, _) => SelectFood(tabIndex, food.Id);
            nameLabel.Click += (_, _) => SelectFood(tabIndex, food.Id);
            descriptionLabel.Click += (_, _) => SelectFood(tabIndex, food.Id);
            detailsLabel.Click += (_, _) => SelectFood(tabIndex, food.Id);
            return card;
        }

        private void SelectFood(int tabIndex, int foodId)
        {
            _selectedFoodIds[tabIndex] = foodId;
            var list = tabIndex == 0 ? communityList : myFoodsList;
            foreach (Control control in list.Controls)
            {
                if (control is Panel card && card.Tag is int id)
                {
                    card.BackColor = id == foodId ? Color.FromArgb(226, 242, 233) : Color.White;
                }
            }

            UpdateDeleteButton();
            SetStatus("Đã chọn món ăn.");
        }

        private void UpdateDeleteButton()
        {
            deleteFoodButton.Enabled = _foodService is not null
                && _selectedFoodIds[1].HasValue
                && foodTabs.SelectedIndex == 1;
        }

        private void UpdatePageControls(int tabIndex)
        {
            if (tabIndex == 0)
            {
                communityPageLabel.Text = $"Trang {_currentPages[0]} / {_totalPages[0]}";
                communityPreviousButton.Enabled = _currentPages[0] > 1;
                communityNextButton.Enabled = _currentPages[0] < _totalPages[0];
            }
            else
            {
                myPageLabel.Text = $"Trang {_currentPages[1]} / {_totalPages[1]}";
                myPreviousButton.Enabled = _currentPages[1] > 1;
                myNextButton.Enabled = _currentPages[1] < _totalPages[1];
            }

            UpdateDeleteButton();
        }

        private void foodList_SizeChanged(object? sender, EventArgs e)
        {
            if (sender is not FlowLayoutPanel list)
            {
                return;
            }

            foreach (Control control in list.Controls)
            {
                if (control is Panel card)
                {
                    card.Width = Math.Max(340, list.ClientSize.Width - 30);
                    foreach (Control child in card.Controls)
                    {
                        if (child is Label label)
                        {
                            label.Width = Math.Max(180, card.Width - 145);
                        }
                    }
                }
            }
        }

        private void SetBusy(bool busy)
        {
            foodTabs.Enabled = !busy;
            communityPreviousButton.Enabled = !busy && _currentPages[0] > 1;
            communityNextButton.Enabled = !busy && _currentPages[0] < _totalPages[0];
            myPreviousButton.Enabled = !busy && _currentPages[1] > 1;
            myNextButton.Enabled = !busy && _currentPages[1] < _totalPages[1];
            addFoodButton.Enabled = !busy && _foodService is not null;
            deleteFoodButton.Enabled = !busy && _foodService is not null
                && _selectedFoodIds[1].HasValue
                && foodTabs.SelectedIndex == 1;
            communityRandomButton.Enabled = !busy && _foodService is not null;
            myRandomButton.Enabled = !busy && _foodService is not null;
            logoutButton.Enabled = !busy;
        }

        private void SetStatus(string message, bool isError = false)
        {
            statusLabel.Text = message;
            statusLabel.ForeColor = isError ? Color.FromArgb(165, 55, 48) : Color.FromArgb(75, 92, 83);
        }

        private static bool IsExpectedServiceError(Exception exception)
        {
            return exception is HttpRequestException
                or TimeoutException
                or InvalidOperationException
                or ArgumentException
                or JsonException
                or OperationCanceledException;
        }

        private static string FormatFoodDetails(FoodItem food)
        {
            return $"{food.Name}\r\n\r\n{food.Description}\r\n\r\n"
                + $"Giá: {food.Price.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))} đ\r\n"
                + $"Địa chỉ: {food.Address}\r\nĐóng góp: {food.ContributorName}";
        }

        private static void ConfigureListLayout(
            TableLayoutPanel layout,
            FlowLayoutPanel actions,
            FlowLayoutPanel list,
            FlowLayoutPanel navigation,
            Control parent)
        {
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(actions, 0, 0);
            layout.Controls.Add(list, 0, 1);
            layout.Controls.Add(navigation, 0, 2);
            layout.Dock = DockStyle.Fill;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.Name = parent.Name + "Layout";
        }

        private static void ConfigureActionButton(Button button, string text)
        {
            button.AutoSize = true;
            button.BackColor = Color.FromArgb(36, 125, 91);
            button.FlatStyle = FlatStyle.Flat;
            button.ForeColor = Color.White;
            button.Margin = new Padding(0, 4, 10, 4);
            button.Padding = new Padding(8, 2, 8, 2);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
        }

        private static void ConfigureFoodList(FlowLayoutPanel list)
        {
            list.AutoScroll = true;
            list.BackColor = Color.FromArgb(247, 250, 248);
            list.Dock = DockStyle.Fill;
            list.FlowDirection = FlowDirection.TopDown;
            list.Padding = new Padding(4);
            list.WrapContents = false;
            list.Name = "foodList";
        }

        private static void ConfigureEmptyLabel(Label label, string text)
        {
            label.AutoSize = false;
            label.Dock = DockStyle.Top;
            label.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label.ForeColor = Color.FromArgb(105, 120, 112);
            label.Height = 90;
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Visible = false;
        }

        private static void ConfigureNavigation(
            FlowLayoutPanel navigation,
            Button previousButton,
            Label pageLabel,
            Button nextButton)
        {
            navigation.Controls.Add(previousButton);
            navigation.Controls.Add(pageLabel);
            navigation.Controls.Add(nextButton);
            navigation.Dock = DockStyle.Fill;
            navigation.FlowDirection = FlowDirection.LeftToRight;
            navigation.Padding = new Padding(0, 6, 0, 0);
            navigation.WrapContents = false;
            previousButton.AutoSize = true;
            previousButton.Text = "‹  Trang trước";
            nextButton.AutoSize = true;
            nextButton.Text = "Trang sau  ›";
            pageLabel.AutoSize = true;
            pageLabel.Margin = new Padding(14, 8, 14, 0);
            pageLabel.ForeColor = Color.FromArgb(70, 85, 78);
        }
    }
}
