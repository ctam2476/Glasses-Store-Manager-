using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public class FormCustomers : Form
    {
        private SplitContainer splitMain = null!;
        private GroupBox gbInput = null!;
        private SplitContainer splitRight = null!;
        
        // Input Fields
        private Label lblMaKH = null!, lblTenKH = null!, lblSDT = null!, lblEmail = null!;
        private Label lblNgayDK = null!, lblDiem = null!, lblTrangThai = null!;
        
        private TextBox txtMaKH = null!, txtTenKH = null!, txtSDT = null!, txtEmail = null!;
        private TextBox txtDiem = null!;
        private DateTimePicker dtpNgayDK = null!;
        private ComboBox cbTrangThai = null!;
        
        // Buttons
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnReset = null!;
        
        // Customers List
        private GroupBox gbList = null!;
        private Panel panelSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCustomers = null!;
        
        // Tabs for Purchase History & Warranty
        private TabControl tabDetail = null!;
        private TabPage tabHistory = null!;
        private TabPage tabWarranty = null!;
        private DataGridView dgvHistory = null!;
        private DataGridView dgvWarranty = null!;

        public FormCustomers()
        {
            InitializeComponent();
            LoadCustomerData();
        }

        private void InitializeComponent()
        {
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = UIHelper.ColorWorkspaceBg;

            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 380
            };
            this.Controls.Add(splitMain);

            // Left Side: Inputs
            gbInput = new GroupBox
            {
                Text = "Thông Tin Khách Hàng",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            splitMain.Panel1.Controls.Add(gbInput);

            int yStart = 35;
            int yGap = 40;
            int inputWidth = 220;

            gbInput.Controls.Add(CreateLabel("Mã Khách (*):", 15, yStart));
            txtMaKH = CreateTextBox(130, yStart, inputWidth);
            txtMaKH.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(txtMaKH);

            gbInput.Controls.Add(CreateLabel("Họ Và Tên (*):", 15, yStart + yGap));
            txtTenKH = CreateTextBox(130, yStart + yGap, inputWidth);
            txtTenKH.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(txtTenKH);

            gbInput.Controls.Add(CreateLabel("Số Điện Thoại:", 15, yStart + yGap * 2));
            txtSDT = CreateTextBox(130, yStart + yGap * 2, inputWidth);
            txtSDT.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(txtSDT);

            gbInput.Controls.Add(CreateLabel("Email Khách:", 15, yStart + yGap * 3));
            txtEmail = CreateTextBox(130, yStart + yGap * 3, inputWidth);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(txtEmail);

            gbInput.Controls.Add(CreateLabel("Ngày Đăng Ký:", 15, yStart + yGap * 4));
            dtpNgayDK = new DateTimePicker
            {
                Location = new Point(130, yStart + yGap * 4),
                Size = new Size(inputWidth, 26),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9.5F)
            };
            gbInput.Controls.Add(dtpNgayDK);

            gbInput.Controls.Add(CreateLabel("Điểm Tích Lũy:", 15, yStart + yGap * 5));
            txtDiem = CreateTextBox(130, yStart + yGap * 5, inputWidth);
            txtDiem.BorderStyle = BorderStyle.FixedSingle;
            txtDiem.ReadOnly = true;
            txtDiem.Text = "0";
            gbInput.Controls.Add(txtDiem);

            gbInput.Controls.Add(CreateLabel("Trạng Thái:", 15, yStart + yGap * 6));
            cbTrangThai = new ComboBox
            {
                Location = new Point(130, yStart + yGap * 6),
                Size = new Size(inputWidth, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cbTrangThai.Items.AddRange(new object[] { "Hoạt động", "Khóa" });
            cbTrangThai.SelectedIndex = 0;
            gbInput.Controls.Add(cbTrangThai);

            // Buttons
            int btnY = yStart + yGap * 7 + 20;
            int btnW = 80;

            btnAdd = CreateButton("Thêm KH", 15, btnY, btnW, UIHelper.ColorBtnSuccess);
            UIHelper.FormatButton(btnAdd, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnAdd.Click += BtnAdd_Click;
            gbInput.Controls.Add(btnAdd);

            btnEdit = CreateButton("Sửa KH", 100, btnY, btnW, UIHelper.ColorBtnWarning);
            UIHelper.FormatButton(btnEdit, UIHelper.ColorBtnWarning, UIHelper.ColorBtnWarningHover);
            btnEdit.Click += BtnEdit_Click;
            gbInput.Controls.Add(btnEdit);

            btnDelete = CreateButton("Xóa KH", 185, btnY, btnW, UIHelper.ColorBtnDanger);
            UIHelper.FormatButton(btnDelete, UIHelper.ColorBtnDanger, UIHelper.ColorBtnDangerHover);
            btnDelete.Click += BtnDelete_Click;
            gbInput.Controls.Add(btnDelete);

            btnReset = CreateButton("Reset", 270, btnY, btnW, UIHelper.ColorBtnSecondary);
            UIHelper.FormatButton(btnReset, UIHelper.ColorBtnSecondary, UIHelper.ColorBtnSecondaryHover);
            btnReset.Click += BtnReset_Click;
            gbInput.Controls.Add(btnReset);


            // Right Side: Top List, Bottom Purchase History & Warranty
            splitRight = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 350
            };
            splitMain.Panel2.Controls.Add(splitRight);

            // Top Customer List
            gbList = new GroupBox
            {
                Text = "Danh Sách Khách Hàng",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(8),
                ForeColor = UIHelper.ColorTextPrimary
            };
            splitRight.Panel1.Controls.Add(gbList);

            panelSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45
            };
            gbList.Controls.Add(panelSearch);

            txtSearch = new TextBox
            {
                Location = new Point(10, 8),
                Size = new Size(300, 26),
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "Tìm theo Tên hoặc Số điện thoại...",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) PerformSearch(); };
            panelSearch.Controls.Add(txtSearch);

            btnSearch = new Button
            {
                Text = "Tìm kiếm",
                Location = new Point(320, 6),
                Size = new Size(100, 28)
            };
            UIHelper.FormatButton(btnSearch, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSearch.Click += (s, e) => PerformSearch();
            panelSearch.Controls.Add(btnSearch);

            dgvCustomers = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvCustomers);
            dgvCustomers.CellClick += DgvCustomers_CellClick;
            gbList.Controls.Add(dgvCustomers);
            dgvCustomers.BringToFront();


            // Bottom Details Tabs
            tabDetail = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };
            splitRight.Panel2.Controls.Add(tabDetail);

            // Tab 1: Lịch sử mua hàng
            tabHistory = new TabPage
            {
                Text = " Lịch Sử Mua Hàng ",
                BackColor = Color.White
            };
            tabDetail.TabPages.Add(tabHistory);

            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvHistory);
            tabHistory.Controls.Add(dgvHistory);

            // Tab 2: Tra cứu bảo hành
            tabWarranty = new TabPage
            {
                Text = " Thông Tin Bảo Hành ",
                BackColor = Color.White
            };
            tabDetail.TabPages.Add(tabWarranty);

            dgvWarranty = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvWarranty);
            tabWarranty.Controls.Add(dgvWarranty);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 25),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 26),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
        }

        private Button CreateButton(string text, int x, int y, int width, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 35),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadCustomerData()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM KHACHHANG");
                dgvCustomers.DataSource = dt;

                if (dgvCustomers.Columns.Count > 0)
                {
                    dgvCustomers.Columns["MaKH"].HeaderText = "Mã KH";
                    dgvCustomers.Columns["TenKH"].HeaderText = "Tên Khách Hàng";
                    dgvCustomers.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    dgvCustomers.Columns["Email"].HeaderText = "Email";
                    dgvCustomers.Columns["NgayDangKy"].HeaderText = "Ngày Đăng Ký";
                    dgvCustomers.Columns["DiemTichLuy"].HeaderText = "Điểm Tích Lũy";
                    dgvCustomers.Columns["TrangThai"].HeaderText = "Trạng Thế";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtMaKH.ReadOnly = true;
                txtTenKH.Text = row.Cells["TenKH"].Value.ToString();
                txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                dtpNgayDK.Value = Convert.ToDateTime(row.Cells["NgayDangKy"].Value);
                txtDiem.Text = row.Cells["DiemTichLuy"].Value.ToString();
                cbTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

                // Tải Lịch sử mua hàng & Bảo hành của riêng khách này
                LoadPurchaseHistory(txtMaKH.Text);
                LoadWarrantyStatus(txtMaKH.Text);
            }
        }

        private void LoadPurchaseHistory(string maKH)
        {
            try
            {
                // Truy vấn JOIN lấy danh sách hóa đơn và số món hàng
                string query = "SELECT H.MaHoaDon, H.NgayLap, H.TongTien, H.TrangThaiThanhToan, KM.TenKM AS KhuyenMai " +
                               "FROM HOADON H " +
                               "LEFT JOIN KHUYENMAI KM ON H.MaKM = KM.MaKM " +
                               "WHERE H.MaKH = @MaKH AND H.TrangThai = N'Hoạt động' " +
                               "ORDER BY H.NgayLap DESC";
                
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@MaKH", maKH) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvHistory.DataSource = dt;

                if (dgvHistory.Columns.Count > 0)
                {
                    dgvHistory.Columns["MaHoaDon"].HeaderText = "Mã Hóa Đơn";
                    dgvHistory.Columns["NgayLap"].HeaderText = "Ngày Mua";
                    dgvHistory.Columns["TongTien"].HeaderText = "Tổng Tiền";
                    dgvHistory.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dgvHistory.Columns["TrangThaiThanhToan"].HeaderText = "Thanh Toán";
                    dgvHistory.Columns["KhuyenMai"].HeaderText = "Khuyến Mãi";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử mua: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWarrantyStatus(string maKH)
        {
            try
            {
                // Gọi View vw_LichSuBaoHanh
                string query = "SELECT * FROM vw_LichSuBaoHanh WHERE SDT_KhachHang = " +
                               "(SELECT SoDienThoai FROM KHACHHANG WHERE MaKH = @MaKH)";
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@MaKH", maKH) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvWarranty.DataSource = dt;

                if (dgvWarranty.Columns.Count > 0)
                {
                    dgvWarranty.Columns["MaBaoHanh"].HeaderText = "Mã Bảo Hành";
                    dgvWarranty.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
                    dgvWarranty.Columns["TenKH"].Visible = false; // ẩn cột trùng lặp
                    dgvWarranty.Columns["SDT_KhachHang"].Visible = false;
                    dgvWarranty.Columns["MaModel"].HeaderText = "Mã Kính";
                    dgvWarranty.Columns["KieuDang"].HeaderText = "Kiểu Dáng";
                    dgvWarranty.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                    dgvWarranty.Columns["NgayKetThuc"].HeaderText = "Hết Hạn";
                    dgvWarranty.Columns["TrangThaiBaoHanh"].HeaderText = "Trạng Thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải lịch sử bảo hành: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            txtMaKH.Clear();
            txtMaKH.ReadOnly = false;
            txtTenKH.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiem.Text = "0";
            cbTrangThai.SelectedIndex = 0;
            txtSearch.Clear();
            dtpNgayDK.Value = DateTime.Today;

            dgvHistory.DataSource = null;
            dgvWarranty.DataSource = null;

            LoadCustomerData();
        }

        private void PerformSearch()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadCustomerData();
                return;
            }

            try
            {
                string query = "SELECT * FROM KHACHHANG WHERE TenKH LIKE @Key OR SoDienThoai LIKE @Key";
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@Key", $"%{keyword}%") };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvCustomers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text) || string.IsNullOrEmpty(txtTenKH.Text))
            {
                MessageBox.Show("Mã Khách Hàng và Họ Tên là bắt buộc!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO KHACHHANG (MaKH, TenKH, SoDienThoai, Email, NgayDangKy, DiemTichLuy, TrangThai) " +
                               "VALUES (@MaKH, @TenKH, @SDT, @Email, @Ngay, 0, @Status)";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaKH", txtMaKH.Text.Trim()),
                    new SqlParameter("@TenKH", txtTenKH.Text.Trim()),
                    new SqlParameter("@SDT", string.IsNullOrEmpty(txtSDT.Text) ? DBNull.Value : txtSDT.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrEmpty(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Ngay", dtpNgayDK.Value.Date),
                    new SqlParameter("@Status", cbTrangThai.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, pars);
                MessageBox.Show("Thêm mới khách hàng thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnReset_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm mới: {ex.Message}", "Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "UPDATE KHACHHANG SET TenKH = @TenKH, SoDienThoai = @SDT, Email = @Email, " +
                               "NgayDangKy = @Ngay, TrangThai = @Status WHERE MaKH = @MaKH";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaKH", txtMaKH.Text.Trim()),
                    new SqlParameter("@TenKH", txtTenKH.Text.Trim()),
                    new SqlParameter("@SDT", string.IsNullOrEmpty(txtSDT.Text) ? DBNull.Value : txtSDT.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrEmpty(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Ngay", dtpNgayDK.Value.Date),
                    new SqlParameter("@Status", cbTrangThai.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, pars);
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnReset_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật: {ex.Message}", "Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có muốn xóa khách hàng này? (Hệ thống sẽ chuyển trạng thái sang Khóa nếu khách đã có lịch sử hóa đơn để bảo toàn CSDL)", 
                                           "Xác Nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM KHACHHANG WHERE MaKH = @MaKH";
                    SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@MaKH", txtMaKH.Text.Trim()) };
                    
                    int res = DatabaseHelper.ExecuteNonQuery(query, pars);
                    if (res > 0)
                    {
                        MessageBox.Show("Xóa khách hàng thành công khỏi hệ thống!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BtnReset_Click(this, EventArgs.Empty);
                    }
                    else
                    {
                        // Khóa tài khoản nếu có hóa đơn liên quan
                        string softQuery = "UPDATE KHACHHANG SET TrangThai = N'Khóa' WHERE MaKH = @MaKH";
                        DatabaseHelper.ExecuteNonQuery(softQuery, pars);
                        MessageBox.Show("Khách hàng này đã có hóa đơn. Hệ thống tự động chuyển trạng thái hoạt động sang 'Khóa'!", "Thao Tác Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BtnReset_Click(this, EventArgs.Empty);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
