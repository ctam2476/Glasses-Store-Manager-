using System;
using System.Drawing;
using System.Windows.Forms;

namespace GlassesStoreManager.Helpers
{
    public static class UIHelper
    {
        // ----------------- MODERN COLOR SYSTEM -----------------
        public static readonly Color ColorSidebarBg = Color.FromArgb(30, 41, 59);     // Slate 800
        public static readonly Color ColorSidebarActive = Color.FromArgb(15, 23, 42); // Slate 900
        public static readonly Color ColorSidebarHover = Color.FromArgb(51, 65, 85);  // Slate 700
        
        public static readonly Color ColorHeaderBg = Color.White;
        public static readonly Color ColorHeaderBorder = Color.FromArgb(226, 232, 240); // Slate 200
        public static readonly Color ColorWorkspaceBg = Color.FromArgb(248, 250, 252); // Slate 50
        
        public static readonly Color ColorTextPrimary = Color.FromArgb(15, 23, 42);   // Slate 900
        public static readonly Color ColorTextSecondary = Color.FromArgb(100, 116, 139); // Slate 500
        
        // Button Colors
        public static readonly Color ColorBtnSuccess = Color.FromArgb(16, 185, 129);  // Emerald 500
        public static readonly Color ColorBtnSuccessHover = Color.FromArgb(5, 150, 105);
        
        public static readonly Color ColorBtnWarning = Color.FromArgb(245, 158, 11);  // Amber 500
        public static readonly Color ColorBtnWarningHover = Color.FromArgb(217, 119, 6);
        
        public static readonly Color ColorBtnDanger = Color.FromArgb(239, 68, 68);    // Red 500
        public static readonly Color ColorBtnDangerHover = Color.FromArgb(220, 38, 38);
        
        public static readonly Color ColorBtnPrimary = Color.FromArgb(59, 130, 246);   // Blue 500
        public static readonly Color ColorBtnPrimaryHover = Color.FromArgb(37, 99, 235);
        
        public static readonly Color ColorBtnSecondary = Color.FromArgb(100, 116, 139); // Slate 500
        public static readonly Color ColorBtnSecondaryHover = Color.FromArgb(71, 85, 105);

        // ----------------- COMPONENT FORMATTING -----------------
        
        /// <summary>
        /// Formats a standard button to a beautiful flat style with dynamic hover effects.
        /// </summary>
        public static void FormatButton(Button btn, Color normalBg, Color hoverBg)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = normalBg;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;
            
            // Mouse Hover Events (Micro-animations)
            btn.MouseEnter -= (s, e) => { }; // Clean up any existing
            btn.MouseEnter += (s, e) => { btn.BackColor = hoverBg; };
            btn.MouseLeave += (s, e) => { btn.BackColor = normalBg; };
        }

        /// <summary>
        /// Formats a DataGridView to a beautiful modern, sleek SaaS-like table.
        /// </summary>
        public static void FormatDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = Color.FromArgb(241, 245, 249); // Slate 100
            
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.EnableHeadersVisualStyles = false;
            
            // Header Styling
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252); // Slate 50
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);   // Slate 600
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeight = 38;
            
            // Cell Row Styling
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42); // Slate 900
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255); // Blue 50
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(29, 78, 216);   // Blue 700
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            
            dgv.RowTemplate.Height = 34;
            
            // Alternating Row Styling
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252); // Slate 50
            
            // Auto size
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Formats a sidebar button with modern flat styling.
        /// </summary>
        public static void FormatSidebarButton(Button btn, bool isActive = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btn.Height = 48;
            
            if (isActive)
            {
                btn.BackColor = ColorSidebarActive;
                // Add a left accent bar in active state if we redraw, but background change is solid enough.
            }
            else
            {
                btn.BackColor = ColorSidebarBg;
                btn.MouseEnter += (s, e) => { if (btn.BackColor != ColorSidebarActive) btn.BackColor = ColorSidebarHover; };
                btn.MouseLeave += (s, e) => { if (btn.BackColor != ColorSidebarActive) btn.BackColor = ColorSidebarBg; };
            }
        }
    }
}
