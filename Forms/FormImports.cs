using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public class FormImports : Form
    {
        private SplitContainer splitMain = null!;
        private GroupBox gbHeader = null!;
        private GroupBox gbAddProduct = null!;
        private GroupBox gbList = null!;
        
        // Header Fields
        private TextBox txtImportId = null!;
        private ComboBox cbSupplier = null!;
        private TextBox txtEmployee = null!;
        private DateTimePicker dtpImportDate = null!;
        private Button btnCreateSlip = null!;
        
        // Add detail fields
        private ComboBox cbGlasses = null!;
        private TextBox txtPrice = null!;
        private NumericUpDown nudQuantity = null!;
        private Button btnAddDetail = null!;
        
        // Details Grid
        private DataGridView dgvDetails = null!;
        private Label lblTotal = null!;
        
        private string activeImportId = string.Empty;

        public FormImports()
        {
            InitializeComponent();
            LoadMetadata();
            ResetForm();
        }

        private void InitializeComponent()
        {
            this.Font = new Font("Segoe UI", 9.5F);
            this.BackColor = UIHelper.ColorWorkspaceBg;

            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 420
            };
            this.Controls.Add(splitMain);

            // Left Layout Panel
            TableLayoutPanel leftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            splitMain.Panel1.Controls.Add(leftLayout);

            // GroupBox 1: Phiếu Nhập
            gbHeader = new GroupBox
            {
                Text = "Tạo Phiếu Nhập Hàng",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            leftLayout.Controls.Add(gbHeader, 0, 0);

            int yStart = 30;
            int yGap = 35;
            int inputWidth = 240;

            gbHeader.Controls.Add(CreateLabel("Mã Phiếu Nhập (*):", 15, yStart));
            txtImportId = CreateTextBox(130, yStart, inputWidth);
            txtImportId.BorderStyle = BorderStyle.FixedSingle;
            gbHeader.Controls.Add(txtImportId);

            gbHeader.Controls.Add(CreateLabel("Nhà Cung Cấp:", 15, yStart + yGap));
            cbSupplier = CreateComboBox(130, yStart + yGap, inputWidth);
            gbHeader.Controls.Add(cbSupplier);

            gbHeader.Controls.Add(CreateLabel("Nhân Viên Nhập:", 15, yStart + yGap * 2));
            txtEmployee = CreateTextBox(130, yStart + yGap * 2, inputWidth);
            txtEmployee.BorderStyle = BorderStyle.FixedSingle;
            txtEmployee.ReadOnly = true;
            txtEmployee.Text = $"{UserSession.EmployeeName} ({UserSession.EmployeeId})";
            gbHeader.Controls.Add(txtEmployee);

            gbHeader.Controls.Add(CreateLabel("Ngày Nhập Kho:", 15, yStart + yGap * 3));
            dtpImportDate = new DateTimePicker
            {
                Location = new Point(130, yStart + yGap * 3),
                Size = new Size(inputWidth, 26),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9.5F)
            };
            gbHeader.Controls.Add(dtpImportDate);

            btnCreateSlip = CreateButton("Khởi Tạo Phiếu Nhập", 130, yStart + yGap * 4 + 5, 240, UIHelper.ColorBtnPrimary);
            UIHelper.FormatButton(btnCreateSlip, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnCreateSlip.Click += BtnCreateSlip_Click;
            gbHeader.Controls.Add(btnCreateSlip);


            // GroupBox 2: Thêm chi tiết kính nhập
            gbAddProduct = new GroupBox
            {
                Text = "Thêm Kính Vào Phiếu Nhập",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                Enabled = false,
                ForeColor = UIHelper.ColorTextPrimary
            };
            leftLayout.Controls.Add(gbAddProduct, 0, 1);

            int yStart2 = 30;

            gbAddProduct.Controls.Add(CreateLabel("Sản Phẩm Kính:", 15, yStart2));
            cbGlasses = CreateComboBox(130, yStart2, inputWidth);
            gbAddProduct.Controls.Add(cbGlasses);

            gbAddProduct.Controls.Add(CreateLabel("Đơn Giá Nhập:", 15, yStart2 + yGap));
            txtPrice = CreateTextBox(130, yStart2 + yGap, inputWidth);
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Text = "500000"; // gợi ý giá nhập mặc định
            gbAddProduct.Controls.Add(txtPrice);

            gbAddProduct.Controls.Add(CreateLabel("Số Lượng Nhập:", 15, yStart2 + yGap * 2));
            nudQuantity = new NumericUpDown
            {
                Location = new Point(130, yStart2 + yGap * 2),
                Size = new Size(inputWidth, 26),
                Minimum = 1,
                Maximum = 1000,
                Value = 10,
                Font = new Font("Segoe UI", 9.5F)
            };
            gbAddProduct.Controls.Add(nudQuantity);

            btnAddDetail = CreateButton("Nhập Thêm Vào Phiếu", 130, yStart2 + yGap * 3 + 10, 240, UIHelper.ColorBtnSuccess);
            UIHelper.FormatButton(btnAddDetail, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnAddDetail.Click += BtnAddDetail_Click;
            gbAddProduct.Controls.Add(btnAddDetail);


            // Right Side: List and Summary
            TableLayoutPanel rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            splitMain.Panel2.Controls.Add(rightLayout);

            gbList = new GroupBox
            {
                Text = "Chi Tiết Phiếu Nhập Hàng Hiện Tại",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            rightLayout.Controls.Add(gbList, 0, 0);

            dgvDetails = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvDetails);
            gbList.Controls.Add(dgvDetails);

            Panel panelSummary = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15)
            };
            
            // Subtle top divider
            Panel summaryBorder = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = UIHelper.ColorHeaderBorder
            };
            panelSummary.Controls.Add(summaryBorder);
            rightLayout.Controls.Add(panelSummary, 0, 1);

            lblTotal = new Label
            {
                Text = "TỔNG GIÁ TRỊ NHẬP KHO: 0 VND",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                ForeColor = UIHelper.ColorBtnPrimaryHover,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelSummary.Controls.Add(lblTotal);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(110, 25),
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 26),
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 26),
                Font = new Font("Segoe UI", 9.5F),
                DropDownStyle = ComboBoxStyle.DropDownList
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

        private void LoadMetadata()
        {
            try
            {
                // Nhà cung cấp
                DataTable dtSup = DatabaseHelper.ExecuteQuery("SELECT MaNCC, TenNCC FROM NHACUNGCAP WHERE TrangThai = N'Hoạt động'");
                cbSupplier.DataSource = dtSup;
                cbSupplier.DisplayMember = "TenNCC";
                cbSupplier.ValueMember = "MaNCC";

                // Mắt kính
                DataTable dtKinh = DatabaseHelper.ExecuteQuery("SELECT MaKinh, MaModel FROM KINH");
                cbGlasses.DataSource = dtKinh;
                cbGlasses.DisplayMember = "MaModel";
                cbGlasses.ValueMember = "MaKinh";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải siêu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            activeImportId = string.Empty;
            txtImportId.ReadOnly = false;
            txtImportId.Text = "PN" + DateTime.Now.ToString("yyyyMMddHHmmss");
            
            gbAddProduct.Enabled = false;
            btnCreateSlip.Enabled = true;
            
            dgvDetails.DataSource = null;
            lblTotal.Text = "TỔNG GIÁ TRỊ NHẬP KHO: 0 VND";
        }

        private void BtnCreateSlip_Click(object? sender, EventArgs e)
        {
            string importId = txtImportId.Text.Trim();
            if (string.IsNullOrEmpty(importId))
            {
                MessageBox.Show("Mã Phiếu Nhập không được trống!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Gọi Stored Procedure sp_TaoPhieuNhap
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaPN", importId),
                    new SqlParameter("@MaNV", UserSession.EmployeeId),
                    new SqlParameter("@MaNCC", cbSupplier.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@NgayNhap", dtpImportDate.Value)
                };

                DatabaseHelper.ExecuteStoreProcedureNonQuery("sp_TaoPhieuNhap", parameters);
                
                activeImportId = importId;
                txtImportId.ReadOnly = true;
                btnCreateSlip.Enabled = false;
                gbAddProduct.Enabled = true;
                
                MessageBox.Show($"Phiếu nhập {importId} đã được khởi tạo! Vui lòng thêm sản phẩm kính nhập kho.", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                RefreshDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo phiếu nhập: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshDetails()
        {
            if (string.IsNullOrEmpty(activeImportId)) return;

            try
            {
                // Tải chi tiết
                string query = "SELECT CTPN.MaKinh, K.MaModel, CTPN.SoLuong, CTPN.DonGiaNhap, (CTPN.SoLuong * CTPN.DonGiaNhap) AS ThanhTien " +
                               "FROM CTPHIEUNHAP CTPN " +
                               "INNER JOIN KINH K ON CTPN.MaKinh = K.MaKinh " +
                               "WHERE CTPN.MaPN = @MaPN AND CTPN.TrangThai = N'Hoạt động'";
                
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@MaPN", activeImportId) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvDetails.DataSource = dt;

                if (dgvDetails.Columns.Count > 0)
                {
                    dgvDetails.Columns["MaKinh"].HeaderText = "Mã Kính";
                    dgvDetails.Columns["MaModel"].HeaderText = "Mã Model";
                    dgvDetails.Columns["SoLuong"].HeaderText = "Số Lượng";
                    dgvDetails.Columns["DonGiaNhap"].HeaderText = "Giá Nhập";
                    dgvDetails.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                    dgvDetails.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                    dgvDetails.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                }

                // Lấy tổng tiền phiếu nhập từ bảng PHIEUNHAP (đã được cập nhật bởi trigger trg_TuDongCapNhatTongTienPhieuNhap!)
                object? totalObj = DatabaseHelper.ExecuteScalar("SELECT TongTien FROM PHIEUNHAP WHERE MaPN = @MaPN", pars);
                decimal total = Convert.ToDecimal(totalObj ?? 0);
                lblTotal.Text = $"TỔNG GIÁ TRỊ NHẬP KHO: {total:N0} VND";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddDetail_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(activeImportId)) return;

            string maKinh = cbGlasses.SelectedValue?.ToString() ?? "";
            int quantity = (int)nudQuantity.Value;
            
            decimal price = 0;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Giá nhập phải là số dương hợp lệ!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Thêm vào chi tiết phiếu nhập.
                // Trigger trg_CapNhatTonKhoKhiNhapHang sẽ tự động cộng dồn số tồn kho cho KINH!
                // Trigger trg_TuDongCapNhatTongTienPhieuNhap tự động cộng tổng tiền của phiếu nhập!
                string query = "INSERT INTO CTPHIEUNHAP (MaPN, MaKinh, SoLuong, DonGiaNhap, TrangThai) " +
                               "VALUES (@MaPN, @MaKinh, @SL, @DonGia, N'Hoạt động')";
                
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaPN", activeImportId),
                    new SqlParameter("@MaKinh", maKinh),
                    new SqlParameter("@SL", quantity),
                    new SqlParameter("@DonGia", price)
                };

                DatabaseHelper.ExecuteNonQuery(query, pars);
                
                MessageBox.Show("Nhập thêm sản phẩm thành công và đã tự động cộng dồn tồn kho!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm chi tiết nhập hàng: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
