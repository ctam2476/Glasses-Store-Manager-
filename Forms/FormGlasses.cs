using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public class FormGlasses : Form
    {
        private SplitContainer splitContainer = null!;
        private GroupBox gbInput = null!;
        private GroupBox gbList = null!;
        
        // Input Fields
        private Label lblMaKinh = null!, lblMaModel = null!, lblKieuDang = null!, lblMauSac = null!;
        private Label lblChatLieu = null!, lblKichThuoc = null!, lblGiaCa = null!, lblTonKho = null!;
        private Label lblThuongHieu = null!, lblLoaiKinh = null!, lblTrangThai = null!;
        
        private TextBox txtMaKinh = null!, txtMaModel = null!, txtKieuDang = null!, txtMauSac = null!;
        private TextBox txtChatLieu = null!, txtKichThuoc = null!, txtGiaCa = null!, txtTonKho = null!;
        private ComboBox cbThuongHieu = null!, cbLoaiKinh = null!, cbTrangThai = null!;
        
        // Action Buttons
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnReset = null!;
        
        // Search & List Controls
        private Panel panelSearch = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private DataGridView dgvGlasses = null!;

        public FormGlasses()
        {
            InitializeComponent();
            LoadComboboxes();
            LoadGlassesData();
        }

        private void InitializeComponent()
        {
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = UIHelper.ColorWorkspaceBg;

            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 430
            };
            this.Controls.Add(splitContainer);

            // Left Side: Input Form
            gbInput = new GroupBox
            {
                Text = "Thông Tin Chi Tiết Mắt Kính",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            splitContainer.Panel1.Controls.Add(gbInput);

            // Build form inputs inside Left Panel
            int yStart = 35;
            int yGap = 36;
            int inputWidth = 250;
            int labelX = 15;
            int inputX = 145;

            lblMaKinh = CreateLabel("Mã Kính (*):", labelX, yStart);
            txtMaKinh = CreateTextBox(inputX, yStart, inputWidth);
            txtMaKinh.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblMaKinh); gbInput.Controls.Add(txtMaKinh);

            lblMaModel = CreateLabel("Mã Model (*):", labelX, yStart + yGap);
            txtMaModel = CreateTextBox(inputX, yStart + yGap, inputWidth);
            txtMaModel.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblMaModel); gbInput.Controls.Add(txtMaModel);

            lblThuongHieu = CreateLabel("Thương Hiệu:", labelX, yStart + yGap * 2);
            cbThuongHieu = CreateComboBox(inputX, yStart + yGap * 2, inputWidth);
            gbInput.Controls.Add(lblThuongHieu); gbInput.Controls.Add(cbThuongHieu);

            lblLoaiKinh = CreateLabel("Loại Kính:", labelX, yStart + yGap * 3);
            cbLoaiKinh = CreateComboBox(inputX, yStart + yGap * 3, inputWidth);
            gbInput.Controls.Add(lblLoaiKinh); gbInput.Controls.Add(cbLoaiKinh);

            lblKieuDang = CreateLabel("Kiểu Dáng:", labelX, yStart + yGap * 4);
            txtKieuDang = CreateTextBox(inputX, yStart + yGap * 4, inputWidth);
            txtKieuDang.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblKieuDang); gbInput.Controls.Add(txtKieuDang);

            lblMauSac = CreateLabel("Màu Sắc:", labelX, yStart + yGap * 5);
            txtMauSac = CreateTextBox(inputX, yStart + yGap * 5, inputWidth);
            txtMauSac.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblMauSac); gbInput.Controls.Add(txtMauSac);

            lblChatLieu = CreateLabel("Chất Liệu Khung:", labelX, yStart + yGap * 6);
            txtChatLieu = CreateTextBox(inputX, yStart + yGap * 6, inputWidth);
            txtChatLieu.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblChatLieu); gbInput.Controls.Add(txtChatLieu);

            lblKichThuoc = CreateLabel("Kích Thước:", labelX, yStart + yGap * 7);
            txtKichThuoc = CreateTextBox(inputX, yStart + yGap * 7, inputWidth);
            txtKichThuoc.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblKichThuoc); gbInput.Controls.Add(txtKichThuoc);

            lblGiaCa = CreateLabel("Giá Bán (VND):", labelX, yStart + yGap * 8);
            txtGiaCa = CreateTextBox(inputX, yStart + yGap * 8, inputWidth);
            txtGiaCa.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblGiaCa); gbInput.Controls.Add(txtGiaCa);

            lblTonKho = CreateLabel("Tồn Kho:", labelX, yStart + yGap * 9);
            txtTonKho = CreateTextBox(inputX, yStart + yGap * 9, inputWidth);
            txtTonKho.BorderStyle = BorderStyle.FixedSingle;
            gbInput.Controls.Add(lblTonKho); gbInput.Controls.Add(txtTonKho);

            lblTrangThai = CreateLabel("Trạng Thái:", labelX, yStart + yGap * 10);
            cbTrangThai = CreateComboBox(inputX, yStart + yGap * 10, inputWidth);
            cbTrangThai.Items.AddRange(new object[] { "Kinh doanh", "Ngừng kinh doanh", "Hết hàng" });
            cbTrangThai.SelectedIndex = 0;
            gbInput.Controls.Add(lblTrangThai); gbInput.Controls.Add(cbTrangThai);

            // Action Buttons
            int btnY = yStart + yGap * 11 + 10;
            int btnW = 90;
            
            btnAdd = CreateButton("Thêm Mới", 15, btnY, btnW, UIHelper.ColorBtnSuccess);
            UIHelper.FormatButton(btnAdd, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnAdd.Click += BtnAdd_Click;
            gbInput.Controls.Add(btnAdd);

            btnEdit = CreateButton("Sửa Kính", 115, btnY, btnW, UIHelper.ColorBtnWarning);
            UIHelper.FormatButton(btnEdit, UIHelper.ColorBtnWarning, UIHelper.ColorBtnWarningHover);
            btnEdit.Click += BtnEdit_Click;
            gbInput.Controls.Add(btnEdit);

            btnDelete = CreateButton("Xóa Kính", 215, btnY, btnW, UIHelper.ColorBtnDanger);
            UIHelper.FormatButton(btnDelete, UIHelper.ColorBtnDanger, UIHelper.ColorBtnDangerHover);
            btnDelete.Click += BtnDelete_Click;
            gbInput.Controls.Add(btnDelete);

            btnReset = CreateButton("Làm Mới", 315, btnY, btnW + 5, UIHelper.ColorBtnSecondary);
            UIHelper.FormatButton(btnReset, UIHelper.ColorBtnSecondary, UIHelper.ColorBtnSecondaryHover);
            btnReset.Click += BtnReset_Click;
            gbInput.Controls.Add(btnReset);

            // Right Side: List and Search
            gbList = new GroupBox
            {
                Text = "Danh Sách Kho Mắt Kính",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            splitContainer.Panel2.Controls.Add(gbList);

            panelSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(5)
            };
            gbList.Controls.Add(panelSearch);

            lblSearch = new Label
            {
                Text = "Tìm kiếm:",
                Location = new Point(10, 15),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = UIHelper.ColorTextSecondary
            };
            panelSearch.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(95, 12),
                Size = new Size(350, 27),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Nhập mã model, thương hiệu, hoặc kiểu dáng...",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) PerformSearch(); };
            panelSearch.Controls.Add(txtSearch);

            btnSearch = new Button
            {
                Text = "Tìm Kiếm",
                Location = new Point(455, 10),
                Size = new Size(110, 30)
            };
            UIHelper.FormatButton(btnSearch, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnSearch.Click += (s, e) => PerformSearch();
            panelSearch.Controls.Add(btnSearch);

            // DataGridView setup
            dgvGlasses = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvGlasses);
            dgvGlasses.CellClick += DgvGlasses_CellClick;
            gbList.Controls.Add(dgvGlasses);
            
            // Bring DataGridView to front so it stays under search panel
            dgvGlasses.BringToFront();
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

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 26),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        private Button CreateButton(string text, int x, int y, int width, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadComboboxes()
        {
            try
            {
                // Thương hiệu
                DataTable dtBrand = DatabaseHelper.ExecuteQuery("SELECT MaThuongHieu, TenThuongHieu FROM THUONGHIEU WHERE TrangThai = N'Hoạt động'");
                cbThuongHieu.DataSource = dtBrand;
                cbThuongHieu.DisplayMember = "TenThuongHieu";
                cbThuongHieu.ValueMember = "MaThuongHieu";

                // Loại kính
                DataTable dtCat = DatabaseHelper.ExecuteQuery("SELECT MaLoaiKinh, TenLoaiKinh FROM LOAIKINH WHERE TrangThai = N'Hoạt động'");
                cbLoaiKinh.DataSource = dtCat;
                cbLoaiKinh.DisplayMember = "TenLoaiKinh";
                cbLoaiKinh.ValueMember = "MaLoaiKinh";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục: {ex.Message}", "Lỗi Tải Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadGlassesData()
        {
            try
            {
                // Gọi View vw_ThongTinKinhDayDu
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM vw_ThongTinKinhDayDu");
                dgvGlasses.DataSource = dt;
                
                // Đổi tiêu đề cột cho đẹp mắt
                if (dgvGlasses.Columns.Count > 0)
                {
                    dgvGlasses.Columns["MaKinh"].HeaderText = "Mã Kính";
                    dgvGlasses.Columns["MaModel"].HeaderText = "Mã Model";
                    dgvGlasses.Columns["TenLoaiKinh"].HeaderText = "Loại Kính";
                    dgvGlasses.Columns["TenThuongHieu"].HeaderText = "Thương Hiệu";
                    dgvGlasses.Columns["XuatXu"].HeaderText = "Xuất Xứ";
                    dgvGlasses.Columns["KieuDang"].HeaderText = "Kiểu Dáng";
                    dgvGlasses.Columns["MauSac"].HeaderText = "Màu";
                    dgvGlasses.Columns["ChatLieuKhung"].HeaderText = "Chất Liệu";
                    dgvGlasses.Columns["KichThuoc"].HeaderText = "Kích Thước";
                    dgvGlasses.Columns["GiaCa"].HeaderText = "Giá Cả";
                    dgvGlasses.Columns["GiaCa"].DefaultCellStyle.Format = "N0";
                    dgvGlasses.Columns["TonKho"].HeaderText = "Tồn Kho";
                    dgvGlasses.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách kính: {ex.Message}", "Lỗi Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvGlasses_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGlasses.Rows[e.RowIndex];
                
                txtMaKinh.Text = row.Cells["MaKinh"].Value.ToString();
                txtMaKinh.ReadOnly = true; // Không cho sửa khóa chính
                
                txtMaModel.Text = row.Cells["MaModel"].Value.ToString();
                txtKieuDang.Text = row.Cells["KieuDang"].Value.ToString();
                txtMauSac.Text = row.Cells["MauSac"].Value.ToString();
                txtChatLieu.Text = row.Cells["ChatLieuKhung"].Value.ToString();
                txtKichThuoc.Text = row.Cells["KichThuoc"].Value.ToString();
                txtGiaCa.Text = Convert.ToDecimal(row.Cells["GiaCa"].Value).ToString("0");
                txtTonKho.Text = row.Cells["TonKho"].Value.ToString();

                cbThuongHieu.Text = row.Cells["TenThuongHieu"].Value.ToString();
                cbLoaiKinh.Text = row.Cells["TenLoaiKinh"].Value.ToString();
                cbTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            txtMaKinh.Clear();
            txtMaKinh.ReadOnly = false;
            txtMaModel.Clear();
            txtKieuDang.Clear();
            txtMauSac.Clear();
            txtChatLieu.Clear();
            txtKichThuoc.Clear();
            txtGiaCa.Clear();
            txtTonKho.Clear();
            txtSearch.Clear();
            
            if (cbThuongHieu.Items.Count > 0) cbThuongHieu.SelectedIndex = 0;
            if (cbLoaiKinh.Items.Count > 0) cbLoaiKinh.SelectedIndex = 0;
            cbTrangThai.SelectedIndex = 0;

            LoadGlassesData();
        }

        private void PerformSearch()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadGlassesData();
                return;
            }

            try
            {
                string query = "SELECT * FROM vw_ThongTinKinhDayDu WHERE MaModel LIKE @Key OR TenThuongHieu LIKE @Key OR TenLoaiKinh LIKE @Key OR KieuDang LIKE @Key";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@Key", $"%{keyword}%")
                };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvGlasses.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tìm kiếm thất bại: {ex.Message}", "Lỗi Tìm Kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKinh.Text) || string.IsNullOrEmpty(txtMaModel.Text))
            {
                MessageBox.Show("Mã Kính và Mã Model là bắt buộc!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal gia = 0;
            int ton = 0;
            if (!decimal.TryParse(txtGiaCa.Text, out gia) || !int.TryParse(txtTonKho.Text, out ton))
            {
                MessageBox.Show("Giá bán và Tồn kho phải là số hợp lệ!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Thực thi Stored Procedure sp_ThemKinh
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaKinh", txtMaKinh.Text.Trim()),
                    new SqlParameter("@MaModel", txtMaModel.Text.Trim()),
                    new SqlParameter("@KieuDang", txtKieuDang.Text.Trim()),
                    new SqlParameter("@MauSac", txtMauSac.Text.Trim()),
                    new SqlParameter("@ChatLieuKhung", txtChatLieu.Text.Trim()),
                    new SqlParameter("@KichThuoc", txtKichThuoc.Text.Trim()),
                    new SqlParameter("@GiaCa", gia),
                    new SqlParameter("@TonKho", ton),
                    new SqlParameter("@MaThuongHieu", cbThuongHieu.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@MaLoaiKinh", cbLoaiKinh.SelectedValue?.ToString() ?? "")
                };

                int res = DatabaseHelper.ExecuteStoreProcedureNonQuery("sp_ThemKinh", parameters);
                
                MessageBox.Show("Thêm mới mắt kính thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnReset_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm mới: {ex.Message}", "Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKinh.Text))
            {
                MessageBox.Show("Vui lòng chọn kính cần sửa từ bảng danh sách!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal gia = 0;
            int ton = 0;
            if (!decimal.TryParse(txtGiaCa.Text, out gia) || !int.TryParse(txtTonKho.Text, out ton))
            {
                MessageBox.Show("Giá bán và Tồn kho phải là số!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "UPDATE KINH SET MaModel = @Model, KieuDang = @Kieu, MauSac = @Mau, ChatLieuKhung = @ChatLieu, " +
                               "KichThuoc = @Kich, GiaCa = @Gia, TonKho = @Ton, MaThuongHieu = @Brand, MaLoaiKinh = @Cat, TrangThai = @Status " +
                               "WHERE MaKinh = @MaKinh";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaKinh", txtMaKinh.Text.Trim()),
                    new SqlParameter("@Model", txtMaModel.Text.Trim()),
                    new SqlParameter("@Kieu", txtKieuDang.Text.Trim()),
                    new SqlParameter("@Mau", txtMauSac.Text.Trim()),
                    new SqlParameter("@ChatLieu", txtChatLieu.Text.Trim()),
                    new SqlParameter("@Kich", txtKichThuoc.Text.Trim()),
                    new SqlParameter("@Gia", gia),
                    new SqlParameter("@Ton", ton),
                    new SqlParameter("@Brand", cbThuongHieu.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@Cat", cbLoaiKinh.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@Status", cbTrangThai.Text)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                MessageBox.Show("Cập nhật thông tin kính thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnReset_Click(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKinh.Text))
            {
                MessageBox.Show("Vui lòng chọn kính cần xóa từ bảng danh sách!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKinh = txtMaKinh.Text.Trim();

            try
            {
                // ── Bước 1: Kiểm tra kính có đang được tham chiếu trong hóa đơn / phiếu nhập không ──
                SqlParameter[] checkPars = new SqlParameter[]
                {
                    new SqlParameter("@MaKinh", SqlDbType.VarChar, 20) { Value = maKinh }
                };

                object? countHD = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM CHITIETHOADON WHERE MaKinh = @MaKinh", checkPars);
                object? countPN = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM CTPHIEUNHAP   WHERE MaKinh = @MaKinh", checkPars);

                bool coLichSu = (Convert.ToInt32(countHD ?? 0) > 0)
                             || (Convert.ToInt32(countPN ?? 0) > 0);

                if (coLichSu)
                {
                    // ── Xóa mềm: chuyển trạng thái sang Ngừng kinh doanh ──
                    var softConfirm = MessageBox.Show(
                        $"Mắt kính [{maKinh}] đã có lịch sử trong hóa đơn hoặc phiếu nhập.\n\n" +
                        "Không thể xóa hoàn toàn để bảo toàn dữ liệu lịch sử.\n\n" +
                        "Bạn có muốn chuyển trạng thái sang \"Ngừng kinh doanh\" thay thế không?",
                        "Không Thể Xóa Cứng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (softConfirm == DialogResult.Yes)
                    {
                        SqlParameter[] softPars = new SqlParameter[]
                        {
                            new SqlParameter("@MaKinh", SqlDbType.VarChar, 20) { Value = maKinh }
                        };
                        DatabaseHelper.ExecuteNonQuery(
                            "UPDATE KINH SET TrangThai = N'Ngừng kinh doanh' WHERE MaKinh = @MaKinh",
                            softPars);

                        MessageBox.Show(
                            $"✅ Đã chuyển [{maKinh}] sang trạng thái \"Ngừng kinh doanh\".\n" +
                            "Kính sẽ không hiển thị trong danh sách bán hàng.",
                            "Xóa Mềm Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        BtnReset_Click(this, EventArgs.Empty);
                    }
                }
                else
                {
                    // ── Xóa cứng: không có tham chiếu nào, an toàn để xóa thật ──
                    var confirm = MessageBox.Show(
                        $"Xác nhận xóa hoàn toàn mắt kính [{maKinh}] khỏi hệ thống?\n\n" +
                        "Thao tác này không thể hoàn tác!",
                        "Xác Nhận Xóa Vĩnh Viễn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        SqlParameter[] delPars = new SqlParameter[]
                        {
                            new SqlParameter("@MaKinh", SqlDbType.VarChar, 20) { Value = maKinh }
                        };
                        DatabaseHelper.ExecuteNonQuery(
                            "DELETE FROM KINH WHERE MaKinh = @MaKinh", delPars);

                        MessageBox.Show(
                            $"✅ Đã xóa hoàn toàn mắt kính [{maKinh}] khỏi cơ sở dữ liệu.",
                            "Xóa Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        BtnReset_Click(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"❌ Lỗi khi xử lý xóa kính:\n{ex.Message}",
                    "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
