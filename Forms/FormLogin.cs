using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GlassesStoreManager.Helpers;

namespace GlassesStoreManager.Forms
{
    public class FormLogin : Form
    {
        private Panel panelHeader = null!;
        private Label labelTitle = null!;
        private Label labelSubtitle = null!;
        
        private Label labelUser = null!;
        private TextBox txtUser = null!;
        private Label labelPassword = null!;
        private TextBox txtPassword = null!;
        
        private Button btnLogin = null!;
        private Button btnExit = null!;
        
        private Panel panelConn = null!;
        private Label labelConn = null!;
        private TextBox txtConn = null!;
        private Button btnTestConn = null!;
        private LinkLabel linkShowConn = null!;
        
        public FormLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG MẮT KÍNH - ĐĂNG NHẬP";
            this.Size = new Size(480, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = UIHelper.ColorWorkspaceBg;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);

            // Header Panel
            panelHeader = new Panel
            {
                Size = new Size(480, 100),
                Location = new Point(0, 0),
                BackColor = UIHelper.ColorSidebarBg
            };

            labelTitle = new Label
            {
                Text = "GLASSES STORE",
                Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                Location = new Point(0, 18),
                Size = new Size(480, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            labelSubtitle = new Label
            {
                Text = "Hệ Thống Quản Lý Cửa Hàng Bán Mắt Kính",
                Font = new Font("Segoe UI", 10F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(203, 213, 225), // lighter gray
                Location = new Point(0, 58),
                Size = new Size(480, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelHeader.Controls.Add(labelTitle);
            panelHeader.Controls.Add(labelSubtitle);
            this.Controls.Add(panelHeader);

            // Login Body
            labelUser = new Label
            {
                Text = "Mã Nhân Viên:",
                Location = new Point(40, 130),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = UIHelper.ColorTextPrimary
            };
            this.Controls.Add(labelUser);

            txtUser = new TextBox
            {
                Location = new Point(40, 160),
                Size = new Size(385, 30),
                Font = new Font("Segoe UI", 12F),
                Text = "NV01", // Gợi ý mặc định
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtUser);

            labelPassword = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(40, 205),
                Size = new Size(400, 25),
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = UIHelper.ColorTextPrimary
            };
            this.Controls.Add(labelPassword);

            txtPassword = new TextBox
            {
                Location = new Point(40, 235),
                Size = new Size(385, 30),
                Font = new Font("Segoe UI", 12F),
                UseSystemPasswordChar = true,
                Text = "admin123", // Gợi ý mặc định
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtPassword);

            // Buttons
            btnLogin = new Button
            {
                Text = "Đăng Nhập",
                Location = new Point(40, 290),
                Size = new Size(180, 45)
            };
            UIHelper.FormatButton(btnLogin, UIHelper.ColorBtnSuccess, UIHelper.ColorBtnSuccessHover);
            btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);

            btnExit = new Button
            {
                Text = "Thoát",
                Location = new Point(245, 290),
                Size = new Size(180, 45)
            };
            UIHelper.FormatButton(btnExit, UIHelper.ColorBtnDanger, UIHelper.ColorBtnDangerHover);
            btnExit.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnExit.Click += (s, e) => this.Close();
            this.Controls.Add(btnExit);

            // Advanced Connection config Link
            linkShowConn = new LinkLabel
            {
                Text = "Cấu hình chuỗi kết nối SQL Server v",
                Location = new Point(40, 360),
                Size = new Size(400, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = UIHelper.ColorBtnPrimary,
                ActiveLinkColor = UIHelper.ColorBtnPrimaryHover,
                LinkBehavior = LinkBehavior.HoverUnderline
            };
            linkShowConn.LinkClicked += LinkShowConn_LinkClicked;
            this.Controls.Add(linkShowConn);

            // Connection Panel (Hidden by default)
            panelConn = new Panel
            {
                Location = new Point(40, 390),
                Size = new Size(385, 80),
                Visible = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            labelConn = new Label
            {
                Text = "Connection String:",
                Location = new Point(5, 5),
                Size = new Size(375, 20),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UIHelper.ColorTextSecondary
            };
            panelConn.Controls.Add(labelConn);

            txtConn = new TextBox
            {
                Text = DatabaseHelper.ConnectionString,
                Location = new Point(5, 25),
                Size = new Size(270, 25),
                Font = new Font("Segoe UI", 8.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
            panelConn.Controls.Add(txtConn);

            btnTestConn = new Button
            {
                Text = "Thử kết nối",
                Location = new Point(280, 23),
                Size = new Size(95, 27)
            };
            UIHelper.FormatButton(btnTestConn, UIHelper.ColorBtnPrimary, UIHelper.ColorBtnPrimaryHover);
            btnTestConn.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnTestConn.Click += BtnTestConn_Click;
            panelConn.Controls.Add(btnTestConn);

            this.Controls.Add(panelConn);
        }

        private void BtnTestConn_Click(object? sender, EventArgs e)
        {
            DatabaseHelper.ConnectionString = txtConn.Text;
            if (DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Kết nối tới SQL Server thành công! Bạn có thể tiến hành đăng nhập.", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LinkShowConn_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (panelConn.Visible)
            {
                panelConn.Visible = false;
                this.Size = new Size(480, 420);
                linkShowConn.Text = "Cấu hình chuỗi kết nối SQL Server v";
            }
            else
            {
                panelConn.Visible = true;
                this.Size = new Size(480, 520);
                linkShowConn.Text = "Ẩn cấu hình chuỗi kết nối SQL Server ^";
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string maNV = txtUser.Text.Trim();
            string matKhau = txtPassword.Text;

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã Nhân Viên và Mật Khẩu!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đồng bộ lại connection string nếu người dùng có nhập ở khung mở rộng
            if (panelConn.Visible)
            {
                DatabaseHelper.ConnectionString = txtConn.Text;
            }

            try
            {
                // Kiểm tra đăng nhập
                string query = "SELECT MaNV, TenNV, ChucVu FROM NHANVIEN WHERE MaNV = @MaNV AND MatKhau = @MatKhau AND TrangThai = N'Đang làm việc'";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNV", maNV),
                    new SqlParameter("@MatKhau", matKhau)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    // Đăng nhập thành công, lưu thông tin phiên
                    UserSession.EmployeeId = dt.Rows[0]["MaNV"].ToString() ?? maNV;
                    UserSession.EmployeeName = dt.Rows[0]["TenNV"].ToString() ?? "Nhân viên";
                    UserSession.Position = dt.Rows[0]["ChucVu"].ToString() ?? "Nhân viên";

                    MessageBox.Show($"Chào mừng {UserSession.EmployeeName} ({UserSession.Position}) đăng nhập thành công!", "Đăng Nhập Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Mã Nhân Viên hoặc Mật Khẩu không chính xác, hoặc tài khoản đã bị khóa!", "Đăng Nhập Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trong quá trình đăng nhập: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
