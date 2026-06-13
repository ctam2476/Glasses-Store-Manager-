using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public partial class FormSales : Form
    {
        private SplitContainer splitMain = null!;
        private GroupBox gbInvoiceHeader = null!;
        private GroupBox gbAddProduct = null!;
        private GroupBox gbCart = null!;
        
        // Header fields
        private TextBox txtInvoiceId = null!;
        private ComboBox cbCustomer = null!;
        private TextBox txtEmployee = null!;
        private ComboBox cbPromotion = null!;
        private Button btnCreateInvoice = null!;
        
        // Add product fields
        private ComboBox cbGlasses = null!;
        private TextBox txtPrice = null!;
        private NumericUpDown nudQuantity = null!;
        private TextBox txtStock = null!;
        private Button btnAddToCart = null!;
        
        // Cart / Details Grid
        private DataGridView dgvCart = null!;
        
        // Checkout panel
        private Panel panelCheckout = null!;
        private Label lblSubtotal = null!;
        private Label lblDiscount = null!;
        private Label lblTotal = null!;
        private ComboBox cbPaymentMethod = null!;
        private Button btnCheckout = null!;
        
        private string activeInvoiceId = string.Empty;

        public FormSales()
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

            // Left Side: Invoice Creation and Adding Products
            TableLayoutPanel leftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            splitMain.Panel1.Controls.Add(leftLayout);

            // GroupBox 1: Hóa đơn
            gbInvoiceHeader = new GroupBox
            {
                Text = "Khởi Tạo Hóa Đơn Mới",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            leftLayout.Controls.Add(gbInvoiceHeader, 0, 0);

            int yStart = 30;
            int yGap = 35;
            int inputWidth = 240;

            gbInvoiceHeader.Controls.Add(CreateLabel("Mã Hóa Đơn (*):", 15, yStart));
            txtInvoiceId = CreateTextBox(130, yStart, inputWidth);
            txtInvoiceId.BorderStyle = BorderStyle.FixedSingle;
            gbInvoiceHeader.Controls.Add(txtInvoiceId);

            gbInvoiceHeader.Controls.Add(CreateLabel("Khách Hàng:", 15, yStart + yGap));
            cbCustomer = CreateComboBox(130, yStart + yGap, inputWidth);
            gbInvoiceHeader.Controls.Add(cbCustomer);

            gbInvoiceHeader.Controls.Add(CreateLabel("Nhân Viên Lập:", 15, yStart + yGap * 2));
            txtEmployee = CreateTextBox(130, yStart + yGap * 2, inputWidth);
            txtEmployee.BorderStyle = BorderStyle.FixedSingle;
            txtEmployee.ReadOnly = true;
            txtEmployee.Text = $"{UserSession.EmployeeName} ({UserSession.EmployeeId})";
            gbInvoiceHeader.Controls.Add(txtEmployee);

            gbInvoiceHeader.Controls.Add(CreateLabel("Khuyến Mãi:", 15, yStart + yGap * 3));
            cbPromotion = CreateComboBox(130, yStart + yGap * 3, inputWidth);
            cbPromotion.SelectedIndexChanged += CbPromotion_SelectedIndexChanged;
            gbInvoiceHeader.Controls.Add(cbPromotion);

            btnCreateInvoice = CreateButton("Tạo Hóa Đơn", 130, yStart + yGap * 4 + 5, 240, UIHelper.ColorBtnPrimary);
            UIHelper.FormatButton(btnCreateInvoice, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnCreateInvoice.Click += BtnCreateInvoice_Click;
            gbInvoiceHeader.Controls.Add(btnCreateInvoice);


            // GroupBox 2: Thêm sản phẩm
            gbAddProduct = new GroupBox
            {
                Text = "Thêm Sản Phẩm Vào Hóa Đơn",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                Enabled = false, // Bị khóa cho tới khi hóa đơn được tạo
                ForeColor = UIHelper.ColorTextPrimary
            };
            leftLayout.Controls.Add(gbAddProduct, 0, 1);

            int yStart2 = 30;

            gbAddProduct.Controls.Add(CreateLabel("Mẫu Mắt Kính:", 15, yStart2));
            cbGlasses = CreateComboBox(130, yStart2, inputWidth);
            cbGlasses.SelectedIndexChanged += CbGlasses_SelectedIndexChanged;
            gbAddProduct.Controls.Add(cbGlasses);

            gbAddProduct.Controls.Add(CreateLabel("Tồn Kho Hiện Tại:", 15, yStart2 + yGap));
            txtStock = CreateTextBox(130, yStart2 + yGap, inputWidth);
            txtStock.BorderStyle = BorderStyle.FixedSingle;
            txtStock.ReadOnly = true;
            gbAddProduct.Controls.Add(txtStock);

            gbAddProduct.Controls.Add(CreateLabel("Đơn Giá Bán:", 15, yStart2 + yGap * 2));
            txtPrice = CreateTextBox(130, yStart2 + yGap * 2, inputWidth);
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.ReadOnly = true;
            gbAddProduct.Controls.Add(txtPrice);

            gbAddProduct.Controls.Add(CreateLabel("Số Lượng Bán:", 15, yStart2 + yGap * 3));
            nudQuantity = new NumericUpDown
            {
                Location = new Point(130, yStart2 + yGap * 3),
                Size = new Size(inputWidth, 26),
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Segoe UI", 9.5F)
            };
            gbAddProduct.Controls.Add(nudQuantity);

            btnAddToCart = CreateButton("Thêm Vào Hóa Đơn", 130, yStart2 + yGap * 4 + 5, 240, UIHelper.ColorBtnSuccess);
            UIHelper.FormatButton(btnAddToCart, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnAddToCart.Click += BtnAddToCart_Click;
            gbAddProduct.Controls.Add(btnAddToCart);


            // Right Side: Shopping Cart / Grid
            TableLayoutPanel rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            splitMain.Panel2.Controls.Add(rightLayout);

            gbCart = new GroupBox
            {
                Text = "Chi Tiết Sản Phẩm Đã Chọn",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Padding = new Padding(12),
                ForeColor = UIHelper.ColorTextPrimary
            };
            rightLayout.Controls.Add(gbCart, 0, 0);

            dgvCart = new DataGridView
            {
                Dock = DockStyle.Fill
            };
            UIHelper.FormatDataGridView(dgvCart);
            gbCart.Controls.Add(dgvCart);

            // Checkout Panel
            panelCheckout = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15)
            };
            
            // Subtle top divider
            Panel checkoutBorder = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = UIHelper.ColorHeaderBorder
            };
            panelCheckout.Controls.Add(checkoutBorder);
            rightLayout.Controls.Add(panelCheckout, 0, 1);

            lblSubtotal = new Label
            {
                Text = "Tổng tiền hàng: 0 VND",
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                Location = new Point(15, 12),
                Size = new Size(350, 22),
                ForeColor = UIHelper.ColorTextSecondary
            };
            panelCheckout.Controls.Add(lblSubtotal);

            lblDiscount = new Label
            {
                Text = "Khuyến mãi áp dụng: 0%",
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                Location = new Point(15, 38),
                Size = new Size(350, 22),
                ForeColor = UIHelper.ColorTextSecondary
            };
            panelCheckout.Controls.Add(lblDiscount);

            lblTotal = new Label
            {
                Text = "TỔNG THÀNH TIỀN: 0 VND",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                Location = new Point(15, 63),
                Size = new Size(350, 32),
                ForeColor = UIHelper.ColorBtnDangerHover
            };
            panelCheckout.Controls.Add(lblTotal);

            Label lblPay = new Label
            {
                Text = "Hình thức TT:",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Location = new Point(15, 102),
                Size = new Size(100, 25),
                ForeColor = UIHelper.ColorTextPrimary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panelCheckout.Controls.Add(lblPay);

            cbPaymentMethod = new ComboBox
            {
                Location = new Point(120, 102),
                Size = new Size(210, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cbPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" });
            cbPaymentMethod.SelectedIndex = 0;
            panelCheckout.Controls.Add(cbPaymentMethod);

            btnCheckout = new Button
            {
                Text = "THANH TOÁN & XUẤT HÓA ĐƠN",
                Location = new Point(15, 138),
                Size = new Size(315, 42),
                Enabled = false
            };
            UIHelper.FormatButton(btnCheckout, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnCheckout.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnCheckout.Click += BtnCheckout_Click;
            panelCheckout.Controls.Add(btnCheckout);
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
                // Khách hàng
                DataTable dtCust = DatabaseHelper.ExecuteQuery("SELECT MaKH, TenKH + ' (' + SoDienThoai + ')' AS Display FROM KHACHHANG WHERE TrangThai = N'Hoạt động'");
                cbCustomer.DataSource = dtCust;
                cbCustomer.DisplayMember = "Display";
                cbCustomer.ValueMember = "MaKH";

                // Khuyến mãi
                DataTable dtKM = DatabaseHelper.ExecuteQuery("SELECT MaKM, TenKM + ' (' + CAST(CAST(PhanTramGiam AS INT) AS VARCHAR) + '%)' AS Display FROM KHUYENMAI WHERE TrangThai = N'Hoạt động' AND TrangThaiKM = N'Đang diễn ra'");
                cbPromotion.DataSource = dtKM;
                cbPromotion.DisplayMember = "Display";
                cbPromotion.ValueMember = "MaKM";

                // Mắt kính
                DataTable dtKinh = DatabaseHelper.ExecuteQuery("SELECT MaKinh, MaModel FROM KINH WHERE TrangThai = N'Kinh doanh' AND TonKho > 0");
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
            activeInvoiceId = string.Empty;
            txtInvoiceId.ReadOnly = false;
            txtInvoiceId.Text = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            
            gbAddProduct.Enabled = false;
            btnCreateInvoice.Enabled = true;
            btnCheckout.Enabled = false;
            
            dgvCart.DataSource = null;
            
            lblSubtotal.Text = "Tổng tiền hàng: 0 VND";
            lblDiscount.Text = "Khuyến mãi áp dụng: 0%";
            lblTotal.Text = "TỔNG THÀNH TIỀN: 0 VND";
        }

        private void BtnCreateInvoice_Click(object? sender, EventArgs e)
        {
            string invoiceId = txtInvoiceId.Text.Trim();
            if (string.IsNullOrEmpty(invoiceId))
            {
                MessageBox.Show("Mã Hóa Đơn không được trống!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Gọi Stored Procedure sp_TaoHoaDon
                // Lưu ý: phải truyền DBNull.Value thực sự (không phải chuỗi rỗng) khi không có khách hàng
                object maKH = (cbCustomer.SelectedValue != null && cbCustomer.SelectedValue != DBNull.Value)
                              ? cbCustomer.SelectedValue
                              : DBNull.Value;
                string maKM = cbPromotion.SelectedValue?.ToString() ?? "KM_NONE";
                if (string.IsNullOrWhiteSpace(maKM)) maKM = "KM_NONE";

                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaHoaDon", SqlDbType.VarChar)  { Value = invoiceId },
                    new SqlParameter("@MaKH",    SqlDbType.VarChar)  { Value = maKH },
                    new SqlParameter("@MaNV",    SqlDbType.VarChar)  { Value = UserSession.EmployeeId },
                    new SqlParameter("@MaKM",    SqlDbType.VarChar)  { Value = maKM }
                };

                DatabaseHelper.ExecuteStoreProcedureNonQuery("sp_TaoHoaDon", pars);
                
                activeInvoiceId = invoiceId;
                txtInvoiceId.ReadOnly = true;
                btnCreateInvoice.Enabled = false;
                gbAddProduct.Enabled = true;
                
                MessageBox.Show($"Hóa đơn {invoiceId} đã được tạo thành công! Hãy thêm sản phẩm.", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                RefreshCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tạo hóa đơn: {ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CbGlasses_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbGlasses.SelectedValue != null)
            {
                string maKinh = cbGlasses.SelectedValue.ToString() ?? "";
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT GiaCa, TonKho FROM KINH WHERE MaKinh = @MaKinh", 
                                                          new SqlParameter[] { new SqlParameter("@MaKinh", maKinh) });
                if (dt.Rows.Count > 0)
                {
                    txtPrice.Text = Convert.ToDecimal(dt.Rows[0]["GiaCa"]).ToString("0");
                    txtStock.Text = dt.Rows[0]["TonKho"].ToString();
                }
            }
        }

        private void CbPromotion_SelectedIndexChanged(object? sender, EventArgs e)  
        {
            if (!string.IsNullOrEmpty(activeInvoiceId))
            {
                // Cập nhật lại khuyến mại cho hóa đơn hiện tại
                string query = "UPDATE HOADON SET MaKM = @MaKM WHERE MaHoaDon = @MaHoaDon";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaKM", cbPromotion.SelectedValue?.ToString() ?? "KM_NONE"),
                    new SqlParameter("@MaHoaDon", activeInvoiceId)
                };
                DatabaseHelper.ExecuteNonQuery(query, pars);
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            if (string.IsNullOrEmpty(activeInvoiceId)) return;

            try
            {
                // 1. Tải DataGridView từ Chi tiết hóa đơn
                string query = "SELECT CTHD.MaKinh, K.MaModel, CTHD.SoLuong, CTHD.DonGia, CTHD.ThanhTien " +
                               "FROM CHITIETHOADON CTHD " +
                               "INNER JOIN KINH K ON CTHD.MaKinh = K.MaKinh " +
                               "WHERE CTHD.MaHoaDon = @MaHD AND CTHD.TrangThai = N'Hoạt động'";
                
                SqlParameter[] pars = new SqlParameter[] { new SqlParameter("@MaHD", activeInvoiceId) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars);
                dgvCart.DataSource = dt;

                if (dgvCart.Columns.Count > 0)
                {
                    dgvCart.Columns["MaKinh"].HeaderText = "Mã Kính";
                    dgvCart.Columns["MaModel"].HeaderText = "Mã Model";
                    dgvCart.Columns["SoLuong"].HeaderText = "Số Lượng";
                    dgvCart.Columns["DonGia"].HeaderText = "Đơn Giá";
                    dgvCart.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    dgvCart.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                    dgvCart.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                }

                // 2. Tải tổng hợp hóa đơn (Tiền gốc, khuyến mại, tiền cuối)
                DataTable dtHD = DatabaseHelper.ExecuteQuery("SELECT TongTien, MaKM FROM HOADON WHERE MaHoaDon = @MaHD", pars);
                if (dtHD.Rows.Count > 0)
                {
                    decimal tongTien = Convert.ToDecimal(dtHD.Rows[0]["TongTien"]);
                    string maKM = dtHD.Rows[0]["MaKM"].ToString() ?? "KM_NONE";

                    // Lấy % giảm giá
                    decimal phanTram = Convert.ToDecimal(DatabaseHelper.ExecuteScalar("SELECT PhanTramGiam FROM KHUYENMAI WHERE MaKM = @MaKM", 
                                                                                     new SqlParameter[] { new SqlParameter("@MaKM", maKM) }) ?? 0);
                    
                    // Tính subtotal bằng cách cộng tất cả dòng trong giỏ hàng
                    decimal subtotal = 0;
                    foreach (DataGridViewRow row in dgvCart.Rows)
                    {
                        if (row.Cells["ThanhTien"].Value != null && row.Cells["ThanhTien"].Value != DBNull.Value)
                            subtotal += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                    }

                    lblSubtotal.Text = $"Tổng tiền hàng: {subtotal:N0} VND";
                    lblDiscount.Text = $"Khuyến mãi áp dụng: {phanTram:0.##}% ({cbPromotion.Text})";
                    lblTotal.Text = $"TỔNG THÀNH TIỀN: {tongTien:N0} VND";

                    // Chỉ cho phép thanh toán khi giỏ hàng có ít nhất 1 sản phẩm và tổng tiền > 0
                    btnCheckout.Enabled = dgvCart.Rows.Count > 0 && tongTien > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới giỏ hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddToCart_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(activeInvoiceId)) return;

            string maKinh = cbGlasses.SelectedValue?.ToString() ?? "";
            int quantity = (int)nudQuantity.Value;
            decimal price = Convert.ToDecimal(txtPrice.Text);

            try
            {
                // Thêm vào giỏ hàng (Chi tiết hóa đơn). 
                // CHÚ Ý: Trigger trg_KiemTraTonKhoTruocKhiBan sẽ kiểm tra tồn kho. 
                // Nếu không đủ hàng, nó sẽ tự động ROLLBACK TRANSACTION và ném lỗi 16!
                string query = "INSERT INTO CHITIETHOADON (MaHoaDon, MaKinh, SoLuong, DonGia, ThanhTien, TrangThai) " +
                               "VALUES (@MaHD, @MaKinh, @SL, @Gia, 0, N'Hoạt động')";
                SqlParameter[] pars = new SqlParameter[]
                {
                    new SqlParameter("@MaHD", activeInvoiceId),
                    new SqlParameter("@MaKinh", maKinh),
                    new SqlParameter("@SL", quantity),
                    new SqlParameter("@Gia", price)
                };

                DatabaseHelper.ExecuteNonQuery(query, pars);

                MessageBox.Show("Thêm sản phẩm thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Cập nhật lại ComboBox kính phòng khi hết hàng
                LoadMetadata();
                RefreshCart();
            }
            catch (Exception ex)
            {
                // Thông báo lỗi do Trigger ném ra
                MessageBox.Show($"Không thể thêm vào hóa đơn: {ex.Message}", "Lỗi Tồn Kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(activeInvoiceId)) return;

            // Lấy hình thức thanh toán đang chọn
            string hinhThuc = cbPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt";

            // Validate: kiểm tra hình thức thanh toán hợp lệ
            string[] validMethods = { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" };
            if (!Array.Exists(validMethods, m => m == hinhThuc))
            {
                MessageBox.Show("Hình thức thanh toán không hợp lệ. Vui lòng chọn lại.",
                                "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo mã giao dịch duy nhất có cả millisecond để tránh trùng
            string transId = "TT" + DateTime.Now.ToString("yyMMddHHmmssfff");
            // Đảm bảo không quá 20 ký tự (TT = 2, 15 số = 17, tổng = 17 ≤ 20)

            var confirm = MessageBox.Show(
                $"Xác nhận thanh toán hóa đơn [{activeInvoiceId}]?\n\n" +
                $"Hình thức: {hinhThuc}\n" +
                $"Tổng tiền: {lblTotal.Text}\n\n" +
                "Hệ thống sẽ tự động:\n" +
                "  1. Cập nhật trạng thái → Đã thanh toán\n" +
                "  2. Tích lũy điểm cho khách hàng\n" +
                "  3. Cấp phiếu bảo hành 1 năm cho từng sản phẩm",
                "Xác Nhận Thanh Toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (confirm == DialogResult.Yes)
            {
                btnCheckout.Enabled = false;
                btnCheckout.Text = "Đang xử lý...";
                try
                {
                    // Thực thi Stored Procedure sp_ThanhToanHoaDon
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@MaTT",       SqlDbType.VarChar,  20) { Value = transId },
                        new SqlParameter("@MaHoaDon",   SqlDbType.VarChar,  20) { Value = activeInvoiceId },
                        new SqlParameter("@HinhThucTT", SqlDbType.NVarChar, 50) { Value = hinhThuc }
                    };

                    DatabaseHelper.ExecuteStoreProcedureNonQuery("sp_ThanhToanHoaDon", parameters);

                    MessageBox.Show(
                        $"✅ Thanh toán thành công hóa đơn [{activeInvoiceId}]!\n" +
                        $"Mã giao dịch: {transId}\n" +
                        "Đã tích lũy điểm và cấp phiếu bảo hành cho khách hàng.",
                        "Thanh Toán Hoàn Tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    ResetForm();
                    LoadMetadata();
                }
                catch (Exception ex)
                {
                    // Hiển thị thông báo lỗi chi tiết để dễ debug
                    string errorDetail = ex.InnerException?.Message ?? ex.Message;
                    MessageBox.Show(
                        $"❌ Thanh toán thất bại!\n\nLỗi: {errorDetail}\n\n" +
                        "Vui lòng kiểm tra:\n" +
                        "  - Stored procedure sp_ThanhToanHoaDon đã được cập nhật chưa?\n" +
                        "  - Hóa đơn có ít nhất 1 sản phẩm không?\n" +
                        "  - Kết nối CSDL có ổn định không?",
                        "Lỗi Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    // Khôi phục nút thanh toán
                    btnCheckout.Enabled = true;
                    btnCheckout.Text = "THANH TOÁN & XUẤT HÓA ĐƠN";
                }
            }
        }
    }
}
