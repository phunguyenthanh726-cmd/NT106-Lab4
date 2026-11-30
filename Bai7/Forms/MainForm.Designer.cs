namespace Bai7
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            titleLabel = new Label();
            userLabel = new Label();
            logoutButton = new Button();
            foodTabs = new TabControl();
            communityTab = new TabPage();
            myFoodsTab = new TabPage();
            communityLayout = new TableLayoutPanel();
            myFoodsLayout = new TableLayoutPanel();
            communityActions = new FlowLayoutPanel();
            myFoodsActions = new FlowLayoutPanel();
            communityList = new FlowLayoutPanel();
            myFoodsList = new FlowLayoutPanel();
            communityNavigation = new FlowLayoutPanel();
            myFoodsNavigation = new FlowLayoutPanel();
            communityRandomButton = new Button();
            myRandomButton = new Button();
            addFoodButton = new Button();
            deleteFoodButton = new Button();
            communityPreviousButton = new Button();
            communityNextButton = new Button();
            myPreviousButton = new Button();
            myNextButton = new Button();
            communityPageLabel = new Label();
            myPageLabel = new Label();
            communityEmptyLabel = new Label();
            myEmptyLabel = new Label();
            statusLabel = new Label();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            foodTabs.SuspendLayout();
            communityTab.SuspendLayout();
            myFoodsTab.SuspendLayout();
            communityLayout.SuspendLayout();
            myFoodsLayout.SuspendLayout();
            communityActions.SuspendLayout();
            myFoodsActions.SuspendLayout();
            communityNavigation.SuspendLayout();
            myFoodsNavigation.SuspendLayout();
            SuspendLayout();
            //
            // rootLayout
            //
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(foodTabs, 0, 1);
            rootLayout.Controls.Add(statusLabel, 0, 2);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(20, 12, 20, 12);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            rootLayout.Name = "rootLayout";
            //
            // headerLayout
            //
            headerLayout.ColumnCount = 3;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            headerLayout.Controls.Add(titleLabel, 0, 0);
            headerLayout.Controls.Add(userLabel, 1, 0);
            headerLayout.Controls.Add(logoutButton, 2, 0);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            //
            // titleLabel
            //
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
            titleLabel.ForeColor = Color.FromArgb(36, 91, 72);
            titleLabel.Text = "HÔM NAY ĂN GÌ?";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.Name = "titleLabel";
            //
            // userLabel
            //
            userLabel.Dock = DockStyle.Fill;
            userLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            userLabel.ForeColor = Color.FromArgb(70, 85, 78);
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            userLabel.Name = "userLabel";
            //
            // logoutButton
            //
            logoutButton.Anchor = AnchorStyles.Right;
            logoutButton.BackColor = Color.FromArgb(36, 125, 91);
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.White;
            logoutButton.Size = new Size(106, 36);
            logoutButton.Text = "Đăng xuất";
            logoutButton.UseVisualStyleBackColor = false;
            logoutButton.Click += logoutButton_Click;
            logoutButton.Name = "logoutButton";
            //
            // foodTabs
            //
            foodTabs.Controls.Add(communityTab);
            foodTabs.Controls.Add(myFoodsTab);
            foodTabs.Dock = DockStyle.Fill;
            foodTabs.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            foodTabs.Name = "foodTabs";
            //
            // communityTab
            //
            communityTab.BackColor = Color.FromArgb(247, 250, 248);
            communityTab.Controls.Add(communityLayout);
            communityTab.Padding = new Padding(12);
            communityTab.Text = "Món ăn cộng đồng";
            communityTab.Name = "communityTab";
            //
            // myFoodsTab
            //
            myFoodsTab.BackColor = Color.FromArgb(247, 250, 248);
            myFoodsTab.Controls.Add(myFoodsLayout);
            myFoodsTab.Padding = new Padding(12);
            myFoodsTab.Text = "Món ăn của tôi";
            myFoodsTab.Name = "myFoodsTab";
            //
            // communityLayout
            //
            ConfigureListLayout(communityLayout, communityActions, communityList, communityNavigation, communityTab);
            communityActions.Controls.Add(communityRandomButton);
            ConfigureActionButton(communityRandomButton, "Chọn món ngẫu nhiên");
            communityRandomButton.Click += communityRandomButton_Click;
            communityPreviousButton.Click += communityPreviousButton_Click;
            communityNextButton.Click += communityNextButton_Click;
            communityList.Controls.Add(communityEmptyLabel);
            ConfigureFoodList(communityList);
            ConfigureEmptyLabel(communityEmptyLabel, "Chưa có món ăn cộng đồng.");
            ConfigureNavigation(communityNavigation, communityPreviousButton, communityPageLabel, communityNextButton);
            //
            // myFoodsLayout
            //
            ConfigureListLayout(myFoodsLayout, myFoodsActions, myFoodsList, myFoodsNavigation, myFoodsTab);
            myFoodsActions.Controls.Add(addFoodButton);
            ConfigureActionButton(addFoodButton, "＋  Thêm món ăn");
            addFoodButton.Click += addFoodButton_Click;
            myFoodsActions.Controls.Add(deleteFoodButton);
            ConfigureActionButton(deleteFoodButton, "Xóa món đã chọn");
            deleteFoodButton.Click += deleteFoodButton_Click;
            myFoodsActions.Controls.Add(myRandomButton);
            ConfigureActionButton(myRandomButton, "Chọn món ngẫu nhiên");
            myRandomButton.Click += myRandomButton_Click;
            myPreviousButton.Click += myPreviousButton_Click;
            myNextButton.Click += myNextButton_Click;
            myFoodsList.Controls.Add(myEmptyLabel);
            ConfigureFoodList(myFoodsList);
            ConfigureEmptyLabel(myEmptyLabel, "Bạn chưa đóng góp món ăn nào.");
            ConfigureNavigation(myFoodsNavigation, myPreviousButton, myPageLabel, myNextButton);
            deleteFoodButton.Enabled = false;
            //
            // statusLabel
            //
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.ForeColor = Color.FromArgb(75, 92, 83);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusLabel.AutoEllipsis = true;
            statusLabel.Name = "statusLabel";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1050, 700);
            Controls.Add(rootLayout);
            MinimumSize = new Size(760, 520);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hôm nay ăn gì?";
            rootLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            foodTabs.ResumeLayout(false);
            communityTab.ResumeLayout(false);
            myFoodsTab.ResumeLayout(false);
            communityLayout.ResumeLayout(false);
            myFoodsLayout.ResumeLayout(false);
            communityActions.ResumeLayout(false);
            myFoodsActions.ResumeLayout(false);
            communityNavigation.ResumeLayout(false);
            myFoodsNavigation.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private Label titleLabel;
        private Label userLabel;
        private Button logoutButton;
        private TabControl foodTabs;
        private TabPage communityTab;
        private TabPage myFoodsTab;
        private TableLayoutPanel communityLayout;
        private TableLayoutPanel myFoodsLayout;
        private FlowLayoutPanel communityActions;
        private FlowLayoutPanel myFoodsActions;
        private FlowLayoutPanel communityList;
        private FlowLayoutPanel myFoodsList;
        private FlowLayoutPanel communityNavigation;
        private FlowLayoutPanel myFoodsNavigation;
        private Button communityRandomButton;
        private Button myRandomButton;
        private Button addFoodButton;
        private Button deleteFoodButton;
        private Button communityPreviousButton;
        private Button communityNextButton;
        private Button myPreviousButton;
        private Button myNextButton;
        private Label communityPageLabel;
        private Label myPageLabel;
        private Label communityEmptyLabel;
        private Label myEmptyLabel;
        private Label statusLabel;
    }
}
