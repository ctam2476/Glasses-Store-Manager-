using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public class FormStatistics : Form
    {
        private Panel panelFilters = null!;
        private TabControl tabReports = null!;
        
        // Filters
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnCalculate = null!;
        private Label lblTotalRevenue = null!;
        
        // Tabs
        private TabPage tabInvoices = null!;
        private TabPage tabGlassesSales = null!;
        private TabPage tabLowStock = null!;
        
        private DataGridView dgvInvoices = null!;
        private DataGridView dgvGlassesSales = null!;
        private DataGridView dgvLowStock = null!;
        
        // Advanced action (Cursor)
        private Button btnCursorBonus = null!;

        public FormStatistics()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void InitializeComponent()
        {
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = UIHelper.ColorWorkspaceBg;

            // Filters Top Panel
            panelFilters = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15)
            };
            this.Controls.Add(panelFilters);

            // Subtle divider at bottom of filters
            Panel filterDivider = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = UIHelper.ColorHeaderBorder
            };
            panelFilters.Controls.Add(filterDivider);

            panelFilters.Controls.Add(new Label { Text = "Từ Ngày:", Location = new Point(15, 20), Size = new Size(80, 25), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), ForeColor = UIHelper.ColorTextPrimary });
            dtpFrom = new DateTimePicker
            {
                Location = new Point(100, 18),
                Size = new Size(150, 26),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-3),
                Font = new Font("Segoe UI", 9.5F)
            };
            panelFilters.Controls.Add(dtpFrom);

            panelFilters.Controls.Add(new Label { Text = "Đến Ngày:", Location = new Point(275, 20), Size = new Size(80, 25), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), ForeColor = UIHelper.ColorTextPrimary });
            dtpTo = new DateTimePicker
            {
                Location = new Point(360, 18),
                Size = new Size(150, 26),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(1),
                Font = new Font("Segoe UI", 9.5F)
            };
            panelFilters.Controls.Add(dtpTo);

            btnCalculate = new Button
            {
                Text = "Tra Cứu Báo Cáo",
                Location = new Point(540, 15),
                Size = new Size(160, 32)
            };
            UIHelper.FormatButton(btnCalculate, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnCalculate.Click += (s, e) => LoadStatistics();
            panelFilters.Controls.Add(btnCalculate);

            lblTotalRevenue = new Label
            {
                Text = "DOANH THU ĐÃ TT: 0 VND | TỔNG GIÁ TRỊ HĐ: 0 VND",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = UIHelper.ColorBtnSuccessHover,
                Location = new Point(15, 60),
                Size = new Size(720, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelFilters.Controls.Add(lblTotalRevenue);

            // Cursor execution (Advanced CSDL requirement)
            btnCursorBonus = new Button
            {
                Text = "Tăng Lương Thâm Niên (Cursor)",
                Location = new Point(540, 60),
                Size = new Size(240, 35)
            };
            UIHelper.FormatButton(btnCursorBonus, Color.FromArgb(139, 92, 246), Color.FromArgb(124, 58, 237)); // Purple
            btnCursorBonus.Click += BtnCursorBonus_Click;
            panelFilters.Controls.Add(btnCursorBonus);


            // Report Tab Control
            tabReports = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Point(12, 6)
            };
            this.Controls.Add(tabReports);

            // Tab 1: Danh sách hóa đơn bán hàng (sử dụng View vw_BaoCaoDoanhThuHoaDon)
            tabInvoices = new TabPage { Text = " Doanh Thu Hóa Đơn (VIEW) ", BackColor = Color.White };
            dgvInvoices = CreateReportGrid();
            tabInvoices.Controls.Add(dgvInvoices);
            tabReports.TabPages.Add(tabInvoices);

            // Tab 2: Thống kê loại kính bán chạy (sử dụng JOIN, GROUP BY, HAVING)
            tabGlassesSales = new TabPage { Text = " Phân Tích Nhóm Kính (GROUP BY) ", BackColor = Color.White };
            dgvGlassesSales = CreateReportGrid();
            tabGlassesSales.Controls.Add(dgvGlassesSales);
            tabReports.TabPages.Add(tabGlassesSales);

            // Tab 3: Kính cảnh báo sắp hết hàng (sử dụng Table-Valued Function)
            tabLowStock = new TabPage { Text = " Cảnh Báo Kho (FUNCTION) ", BackColor = Color.White };
            dgvLowStock = CreateReportGrid();
            tabLowStock.Controls.Add(dgvLowStock);
            tabReports.TabPages.Add(tabLowStock);

            // Ensure grid stays behind filter panel
            tabReports.BringToFront();
        }

        private DataGridView CreateReportGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgv);
            return dgv;
        }

        private void LoadStatistics()
        {
            DateTime start = dtpFrom.Value.Date;
            DateTime end = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

            try
            {
                // 1. Tính tổng doanh thu bằng cách gọi scalar function: fn_TinhDoanhThuTheoGiaiDoan
                string qRevenue = "SELECT dbo.fn_TinhDoanhThuTheoGiaiDoan(@Start, @End)";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@Start", start),
                    new SqlParameter("@End", end)
                };
                decimal total = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(qRevenue, pars) ?? 0);

                // 2. Tải hóa đơn từ VIEW vw_BaoCaoDoanhThuHoaDon lọc theo thời gian
                string qInvoices = "SELECT * FROM vw_BaoCaoDoanhThuHoaDon WHERE NgayLap BETWEEN @Start AND @End ORDER BY NgayLap DESC";
                DataTable dtInvoices = DatabaseHelper.ExecuteQuery(qInvoices, pars);
                dgvInvoices.DataSource = dtInvoices;

                // Tính tổng tiền của toàn bộ hóa đơn hiển thị (bao gồm cả chưa thanh toán)
                decimal totalInvoices = 0;
                foreach (DataRow row in dtInvoices.Rows)
                {
                    if (row["TongTien"] != DBNull.Value)
                    {
                        totalInvoices += Convert.ToDecimal(row["TongTien"]);
                    }
                }

                lblTotalRevenue.Text = $"DOANH THU ĐÃ TT: {total:N0} VND | TỔNG GIÁ TRỊ HĐ: {totalInvoices:N0} VND";

                if (dgvInvoices.Columns.Count > 0)
                {
                    dgvInvoices.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
                    dgvInvoices.Columns["NgayLap"].HeaderText = "Ngày Lập";
                    dgvInvoices.Columns["TenKH"].HeaderText = "Khách Hàng";
                    dgvInvoices.Columns["SDT_KhachHang"].HeaderText = "SĐT Khách";
                    dgvInvoices.Columns["NhanVienLap"].HeaderText = "Nhân Viên";
                    dgvInvoices.Columns["KhuyenMaiApDung"].HeaderText = "Khuyến Mãi";
                    dgvInvoices.Columns["PhanTramGiam"].HeaderText = "% Giảm";
                    dgvInvoices.Columns["TongTien"].HeaderText = "Tổng Tiền";
                    dgvInvoices.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dgvInvoices.Columns["TrangThaiThanhToan"].HeaderText = "Thanh Toán";
                    dgvInvoices.Columns["GhiChu"].HeaderText = "Ghi Chú";
                }

                // 3. Tải Phân tích nhóm kính bán chạy (Sử dụng JOIN + GROUP BY + HAVING từ đề bài)
                string qGroup = "SELECT LK.TenLoaiKinh, COUNT(CTHD.MaKinh) AS SoLuotGiaoDich, SUM(CTHD.SoLuong) AS TongSoLuongBan, " +
                                "SUM(CTHD.ThanhTien) AS DoanhThuChuaGiamGia, AVG(CTHD.DonGia) AS GiaBanTrungBinh " +
                                "FROM CHITIETHOADON CTHD " +
                                "INNER JOIN KINH K ON CTHD.MaKinh = K.MaKinh " +
                                "INNER JOIN LOAIKINH LK ON K.MaLoaiKinh = LK.MaLoaiKinh " +
                                "INNER JOIN HOADON H ON CTHD.MaHoaDon = H.MaHoaDon " +
                                "WHERE H.NgayLap BETWEEN @Start AND @End AND H.TrangThaiThanhToan = N'Đã thanh toán' AND CTHD.TrangThai = N'Hoạt động' " +
                                "GROUP BY LK.TenLoaiKinh " +
                                "HAVING SUM(CTHD.ThanhTien) > 3000000 " +
                                "ORDER BY TongSoLuongBan DESC";
                DataTable dtGroup = DatabaseHelper.ExecuteQuery(qGroup, pars);
                dgvGlassesSales.DataSource = dtGroup;
                if (dgvGlassesSales.Columns.Count > 0)
                {
                    dgvGlassesSales.Columns["TenLoaiKinh"].HeaderText = "Loại Mắt Kính";
                    dgvGlassesSales.Columns["SoLuotGiaoDich"].HeaderText = "Số Lượt Giao Dịch";
                    dgvGlassesSales.Columns["TongSoLuongBan"].HeaderText = "Số Lượng Bán Ra";
                    dgvGlassesSales.Columns["DoanhThuChuaGiamGia"].HeaderText = "Doanh Thu (Chưa CK)";
                    dgvGlassesSales.Columns["DoanhThuChuaGiamGia"].DefaultCellStyle.Format = "N0";
                    dgvGlassesSales.Columns["GiaBanTrungBinh"].HeaderText = "Giá Bán TB";
                    dgvGlassesSales.Columns["GiaBanTrungBinh"].DefaultCellStyle.Format = "N0";
                }

                // 4. Tải danh sách kính sắp hết hàng bằng Table-valued Function: fn_LayDanhSachKinhSapHetHang (ngưỡng 15)
                string qLowStock = "SELECT * FROM dbo.fn_LayDanhSachKinhSapHetHang(15)";
                DataTable dtLowStock = DatabaseHelper.ExecuteQuery(qLowStock);
                dgvLowStock.DataSource = dtLowStock;
                if (dgvLowStock.Columns.Count > 0)
                {
                    dgvLowStock.Columns["MaKinh"].HeaderText = "Mã Kính";
                    dgvLowStock.Columns["MaModel"].HeaderText = "Mã Model";
                    dgvLowStock.Columns["TonKho"].HeaderText = "Số Tồn Hiện Tại";
                    dgvLowStock.Columns["TenThuongHieu"].HeaderText = "Thương Hiệu";
                    dgvLowStock.Columns["TenLoaiKinh"].HeaderText = "Loại Kính";
                    dgvLowStock.Columns["GiaCa"].HeaderText = "Đơn Giá Bán";
                    dgvLowStock.Columns["GiaCa"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thống kê: {ex.Message}", "Lỗi Báo Cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCursorBonus_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Duyệt tăng lương thâm niên?\n" +
                                           "Thủ tục này sẽ sử dụng CURSOR SQL Server để tự động duyệt qua tất cả nhân viên bán hàng " +
                                           "có thời gian làm việc > 1 năm và tăng 10% lương cơ bản.", 
                                           "Chạy Cursor Tăng Lương", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Chạy Procedure sp_TangLuongNhanVienThamNien
                    DatabaseHelper.ExecuteStoreProcedureNonQuery("sp_TangLuongNhanVienThamNien");
                    
                    MessageBox.Show("Thực thi Cursor tăng lương thâm niên thành công!\nVui lòng xem danh sách log trong SQL Server.", 
                                    "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Thực thi thất bại: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
