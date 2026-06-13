using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GlassesStoreManager.Helpers;
using Microsoft.Data.SqlClient;
namespace GlassesStoreManager.Forms
{
    public class FormMain : Form
    {
        private Panel panelSidebar = null!;
        private Panel panelHeader = null!;
        private Panel panelWorkspace = null!;
        
        private Label labelLogo = null!;
        private Label labelUserStatus = null!;
        private Label labelPageTitle = null!;
        
        private Button btnHome = null!;
        private Button btnGlasses = null!;
        private Button btnCustomers = null!;
        private Button btnSales = null!;
        private Button btnImports = null!;
        private Button btnStats = null!;
        private Button btnLogout = null!;
        
        // Home Overview Controls
        private Panel panelHome = null!;
        private Label lblTotalGlasses = null!;
        private Label lblTotalCustomers = null!;
        private Label lblTodaySales = null!;
        private Label lblOutofStock = null!;

        public FormMain()
        {
            InitializeComponent();
            SetActiveButton(btnHome);
            LoadHomeOverview();
        }

        private void SetActiveButton(Button activeBtn)
        {
            // Reset all menu buttons to base sidebar color
            btnHome.BackColor = UIHelper.ColorSidebarBg;
            btnGlasses.BackColor = UIHelper.ColorSidebarBg;
            btnCustomers.BackColor = UIHelper.ColorSidebarBg;
            btnSales.BackColor = UIHelper.ColorSidebarBg;
            btnImports.BackColor = UIHelper.ColorSidebarBg;
            btnStats.BackColor = UIHelper.ColorSidebarBg;

            // Mark active button
            if (activeBtn != btnLogout)
            {
                activeBtn.BackColor = UIHelper.ColorSidebarActive;
            }
        }

        private void InitializeComponent()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG MẮT KÍNH - TRANG CHỦ";
            this.Size = new Size(1280, 800);
            this.MinimumSize = new Size(1024, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);
            this.BackColor = UIHelper.ColorWorkspaceBg;

            // Left Sidebar
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = UIHelper.ColorSidebarBg
            };

            // Top Header
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = UIHelper.ColorHeaderBg,
                BorderStyle = BorderStyle.None
            };
            
            // Modern thin border at bottom of header
            Panel headerDivider = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = UIHelper.ColorHeaderBorder
            };
            panelHeader.Controls.Add(headerDivider);

            // Workspace
            panelWorkspace = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.ColorWorkspaceBg,
                Padding = new Padding(20)
            };

            // CRITICAL FIX: Add in reverse order of Docking (Workspace first, then Header, then Sidebar)
            // to ensure Workspace doesn't slip under the sidebar/header!
            this.Controls.Add(panelWorkspace);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelSidebar);

            // Logo & Title inside Sidebar
            labelLogo = new Label
            {
                Text = "CỬA HÀNG MẮT KÍNH",
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 15),
                Size = new Size(210, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelSidebar.Controls.Add(labelLogo);

            // Divider in Sidebar
            Panel divider = new Panel
            {
                BackColor = Color.FromArgb(51, 65, 85),
                Location = new Point(15, 55),
                Size = new Size(200, 1)
            };
            panelSidebar.Controls.Add(divider);

            // Navigation Buttons on Sidebar
            int startY = 70;
            int btnHeight = 48;
            int gap = 6;

            btnHome = CreateSidebarButton("Trang Chủ Tổng Quan", startY, Color.FromArgb(59, 130, 246));
            btnHome.Click += (s, e) => { SetActiveButton(btnHome); ShowHomePanel(); };
            panelSidebar.Controls.Add(btnHome);

            btnGlasses = CreateSidebarButton("Quản Lý Kính / Kho", startY + (btnHeight + gap) * 1);
            btnGlasses.Click += (s, e) => { SetActiveButton(btnGlasses); LoadChildForm(new FormGlasses(), "QUẢN LÝ DANH MỤC MẮT KÍNH & KHO HÀNG"); };
            panelSidebar.Controls.Add(btnGlasses);

            btnCustomers = CreateSidebarButton("Khách Hàng & Bảo Hành", startY + (btnHeight + gap) * 2);
            btnCustomers.Click += (s, e) => { SetActiveButton(btnCustomers); LoadChildForm(new FormCustomers(), "QUẢN LÝ KHÁCH HÀNG & BẢO HÀNH SẢN PHẨM"); };
            panelSidebar.Controls.Add(btnCustomers);

            btnSales = CreateSidebarButton("Hóa Đơn & Bán Hàng", startY + (btnHeight + gap) * 3);
            btnSales.Click += (s, e) => { SetActiveButton(btnSales); LoadChildForm(new FormSales(), "MODULE QUẢN LÝ BÁN HÀNG & LẬP HÓA ĐƠN CHUYÊN NGHIỆP"); };
            panelSidebar.Controls.Add(btnSales);

            btnImports = CreateSidebarButton("Nhập Hàng Kho", startY + (btnHeight + gap) * 4);
            btnImports.Click += (s, e) => {
                if (!UserSession.IsAdmin)
                {
                    MessageBox.Show("Chức năng nhập kho chỉ dành riêng cho quyền Quản lý!", "Từ Chối Truy Cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SetActiveButton(btnImports);
                LoadChildForm(new FormImports(), "QUẢN LÝ NHẬP HÀNG & PHIẾU NHẬP KHO"); 
            };
            panelSidebar.Controls.Add(btnImports);

            btnStats = CreateSidebarButton("Thống Kê Doanh Thu", startY + (btnHeight + gap) * 5);
            btnStats.Click += (s, e) => {
                if (!UserSession.IsAdmin)
                {
                    MessageBox.Show("Chức năng xem báo cáo thống kê chỉ dành riêng cho quyền Quản lý!", "Từ Chối Truy Cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SetActiveButton(btnStats);
                LoadChildForm(new FormStatistics(), "THỐNG KÊ DOANH THU & BÁO CÁO CỬA HÀNG"); 
            };
            panelSidebar.Controls.Add(btnStats);

            btnLogout = CreateSidebarButton("Đăng Xuất Hệ Thống", startY + (btnHeight + gap) * 8, Color.FromArgb(239, 68, 68));
            btnLogout.Click += BtnLogout_Click;
            panelSidebar.Controls.Add(btnLogout);

            // Controls inside Top Header
            labelPageTitle = new Label
            {
                Text = "TRANG CHỦ TỔNG QUAN HỆ THỐNG",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = UIHelper.ColorTextPrimary,
                Location = new Point(20, 16),
                Size = new Size(600, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelHeader.Controls.Add(labelPageTitle);

            labelUserStatus = new Label
            {
                Text = $"Nhân viên: {UserSession.EmployeeName} ({UserSession.Position}) | Lịch trực: {DateTime.Now:dd/MM/yyyy}",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = UIHelper.ColorTextSecondary,
                Location = new Point(650, 18),
                Size = new Size(380, 25),
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Right,
                Padding = new Padding(0, 0, 20, 0)
            };
            panelHeader.Controls.Add(labelUserStatus);

            // Setup Home Panel inside panelWorkspace
            panelHome = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.ColorWorkspaceBg
            };
            panelWorkspace.Controls.Add(panelHome);
            
            // Build home components
            BuildHomeDashboard();
        }

        private Button CreateSidebarButton(string text, int y, Color? customBgColor = null)
        {
            Button btn = new Button
            {
                Text = "   " + text,
                Location = new Point(10, y),
                Size = new Size(210, 48),
                BackColor = customBgColor ?? UIHelper.ColorSidebarBg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            Color baseBg = customBgColor ?? UIHelper.ColorSidebarBg;
            Color hoverBg = customBgColor != null ? Color.FromArgb(
                Math.Min(customBgColor.Value.R + 25, 255),
                Math.Min(customBgColor.Value.G + 25, 255),
                Math.Min(customBgColor.Value.B + 25, 255)) : UIHelper.ColorSidebarHover;

            btn.MouseEnter += (s, e) => { if (btn.BackColor != UIHelper.ColorSidebarActive) btn.BackColor = hoverBg; };
            btn.MouseLeave += (s, e) => { if (btn.BackColor != UIHelper.ColorSidebarActive) btn.BackColor = baseBg; };

            return btn;
        }

        private void BuildHomeDashboard()
        {
            // Title
            Label lblWelcome = new Label
            {
                Text = $"Xin chào, {UserSession.EmployeeName}!",
                Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(600, 35)
            };
            panelHome.Controls.Add(lblWelcome);

            Label lblDesc = new Label
            {
                Text = "Chào mừng bạn đến với hệ thống quản trị cơ sở dữ liệu cửa hàng mắt kính. Dưới đây là thông số nhanh trong ngày:",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                Location = new Point(10, 45),
                Size = new Size(800, 25),
                ForeColor = Color.FromArgb(127, 140, 141)
            };
            panelHome.Controls.Add(lblDesc);

            // Cards container
            TableLayoutPanel layoutCards = new TableLayoutPanel
            {
                Location = new Point(10, 80),
                Size = new Size(980, 150),
                ColumnCount = 4,
                RowCount = 1
            };
            layoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelHome.Controls.Add(layoutCards);

            // Card 1: Total glasses
            Panel card1 = CreateOverviewCard("TỔNG MẪU MẮT KÍNH", "0 mẫu kính", Color.FromArgb(52, 152, 219));
            lblTotalGlasses = (Label)card1.Controls[1];
            layoutCards.Controls.Add(card1, 0, 0);

            // Card 2: Out of stock
            Panel card2 = CreateOverviewCard("SẮP HẾT HÀNG", "0 mẫu kính", Color.FromArgb(230, 126, 34));
            lblOutofStock = (Label)card2.Controls[1];
            layoutCards.Controls.Add(card2, 1, 0);

            // Card 3: Today's Revenue
            Panel card3 = CreateOverviewCard("DOANH THU HÔM NAY", "0 VND", Color.FromArgb(46, 204, 113));
            lblTodaySales = (Label)card3.Controls[1];
            layoutCards.Controls.Add(card3, 2, 0);

            // Card 4: Total customers
            Panel card4 = CreateOverviewCard("KHÁCH HÀNG ĐĂNG KÝ", "0 thành viên", Color.FromArgb(155, 89, 182));
            lblTotalCustomers = (Label)card4.Controls[1];
            layoutCards.Controls.Add(card4, 3, 0);

            // Info guide block
            GroupBox gbGuide = new GroupBox
            {
                Text = "Thông tin Đồ án & Bản quyền CSDL",
                Location = new Point(10, 260),
                Size = new Size(980, 250),
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                Padding = new Padding(15)
            };

            Label lblGuideText = new Label
            {
                Text = "ĐỒ ÁN MÔN HỌC: HỆ QUẢN TRỊ CƠ SỞ DỮ LIỆU\n" +
                       "Đề tài: Xây dựng hệ thống quản lý cửa hàng bán mắt kính bằng SQL Server & C#\n\n" +
                       "Các tính năng cơ sở dữ liệu đã tích hợp:\n" +
                       "1. Thiết kế cơ sở dữ liệu chuẩn hóa 3NF gồm 13 bảng đầy đủ ràng buộc khóa ngoại, CHECK, UNIQUE.\n" +
                       "2. Thực thi giao dịch (Transaction) trong bán hàng, thanh toán và nhập hàng nhằm đảm bảo toàn vẹn.\n" +
                       "3. Tích hợp Triggers tự động hóa cập nhật tồn kho khi nhập/bán, tích điểm thành viên và kiểm tra hàng tồn.\n" +
                       "4. Cung cấp 5 Stored Procedures, 5 Functions thực hiện các phép toán phức tạp và 3 View đa chiều.\n" +
                       "5. Tách biệt tài khoản và phân quyền Login/User/Role trên SQL Server cực kỳ bảo mật.\n\n" +
                       "Nhấn vào menu bên trái để trải nghiệm các phân hệ quản lý.",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Location = new Point(15, 30),
                Size = new Size(950, 200),
                TextAlign = ContentAlignment.TopLeft
            };
            gbGuide.Controls.Add(lblGuideText);
            panelHome.Controls.Add(gbGuide);
        }

        private Panel CreateOverviewCard(string title, string value, Color accentColor)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(10),
                Padding = new Padding(15),
                BorderStyle = BorderStyle.None
            };
            
            // Subtle border top to signify the accent color
            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accentColor
            };
            card.Controls.Add(topBar);

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(10, 45),
                Size = new Size(200, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(10, 20),
                Size = new Size(200, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            
            return card;
        }

        private void LoadHomeOverview()
        {
            try
            {
                // 1. Tổng mẫu kính
                string q1 = "SELECT COUNT(*) FROM KINH WHERE TrangThai = N'Kinh doanh'";
                int countGlasses = Convert.ToInt32(DatabaseHelper.ExecuteScalar(q1) ?? 0);
                lblTotalGlasses.Text = $"{countGlasses} mẫu kính";

                // 2. Sắp hết hàng (tồn kho dưới 15)
                string q2 = "SELECT COUNT(*) FROM KINH WHERE TonKho <= 15 AND TrangThai = N'Kinh doanh'";
                int outofStock = Convert.ToInt32(DatabaseHelper.ExecuteScalar(q2) ?? 0);
                lblOutofStock.Text = $"{outofStock} mẫu kính";

                // 3. Khách hàng
                string q3 = "SELECT COUNT(*) FROM KHACHHANG WHERE TrangThai = N'Hoạt động'";
                int customers = Convert.ToInt32(DatabaseHelper.ExecuteScalar(q3) ?? 0);
                lblTotalCustomers.Text = $"{customers} thành viên";

                // 4. Doanh thu hôm nay
                DateTime today = DateTime.Today;
                string q4 = "SELECT SUM(TongTien) FROM HOADON WHERE NgayLap >= @Today AND TrangThaiThanhToan = N'Đã thanh toán' AND TrangThai = N'Hoạt động'";
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@Today", today) };
                decimal revenueToday = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(q4, pars) ?? 0);
                lblTodaySales.Text = $"{revenueToday:N0} VND";
            }
            catch
            {
                // Fail silently if DB not yet loaded
                lblTotalGlasses.Text = "Chưa kết nối CSDL";
                lblOutofStock.Text = "Chưa kết nối CSDL";
                lblTotalCustomers.Text = "Chưa kết nối CSDL";
                lblTodaySales.Text = "Chưa kết nối CSDL";
            }
        }

        private void ShowHomePanel()
        {
            panelWorkspace.Controls.Clear();
            panelWorkspace.Controls.Add(panelHome);
            labelPageTitle.Text = "TRANG CHỦ TỔNG QUAN HỆ THỐNG";
            LoadHomeOverview();
        }

        private void LoadChildForm(Form childForm, string pageTitle)
        {
            panelWorkspace.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelWorkspace.Controls.Add(childForm);
            labelPageTitle.Text = pageTitle;
            childForm.Show();
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có thực sự muốn đăng xuất tài khoản làm việc hiện tại?", "Đăng Xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                UserSession.EmployeeId = string.Empty;
                UserSession.EmployeeName = string.Empty;
                UserSession.Position = string.Empty;
                
                this.Hide();
                FormLogin lf = new FormLogin();
                if (lf.ShowDialog() == DialogResult.OK)
                {
                    this.Show();
                    labelUserStatus.Text = $"Nhân viên: {UserSession.EmployeeName} ({UserSession.Position}) | Lịch trực: {DateTime.Now:dd/MM/yyyy}";
                    ShowHomePanel();
                }
                else
                {
                    this.Close();
                }
            }
        }
    }
}
