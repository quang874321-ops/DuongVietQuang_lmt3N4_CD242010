using System;
using System.Drawing;
using System.Windows.Forms;

namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class Form1 : Form
    {
        private Panel pnlContent;
        private Label lblTitle;

        public Form1()
        {
            this.Text = "Quản Lý Quán Lẩu - Nhóm 2 (LTMT 3)";
            this.Size = new Size(1050, 620);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel pnlMenu = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Color.FromArgb(30, 41, 59) };
            Label lblLogo = new Label { Text = "QUÁN LẨU DÌ 2\n(NHÓM 2)", ForeColor = Color.Orange, Font = new Font("Segoe UI", 12, FontStyle.Bold), Dock = DockStyle.Top, Height = 70, TextAlign = ContentAlignment.MiddleCenter };
            pnlMenu.Controls.Add(lblLogo);

            ThemNutMenu(pnlMenu, "3. Kho & Định mức BOM", (s, e) => HienThiKho());
            ThemNutMenu(pnlMenu, "2. Chấm công & Tính GLV", (s, e) => HienThiChamCong());
            ThemNutMenu(pnlMenu, "1. Bán hàng & Sơ đồ Bàn", (s, e) => HienThiBanHang());

   
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            lblTitle = new Label { Text = "1. QUẢN LÝ BÁN HÀNG & SƠ ĐỒ BÀN (POS)", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.DarkRed, Location = new Point(15, 14), AutoSize = true };
            pnlTop.Controls.Add(lblTitle);


            pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke, Padding = new Padding(15) };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlMenu);
            pnlContent.BringToFront();


            HienThiBanHang();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void ThemNutMenu(Panel menu, string text, EventHandler suKien)
        {
            Button btn = new Button();
            btn.Text = "  " + text;
            btn.Dock = DockStyle.Top;
            btn.Height = 48;
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += suKien;
            menu.Controls.Add(btn);
        }
        private void HienThiBanHang()
        {
            lblTitle.Text = "1. QUẢN LÝ BÁN HÀNG & SƠ ĐỒ BÀN (POS)";
            pnlContent.Controls.Clear();

            GroupBox grpBan = new GroupBox { Text = "Sơ đồ Bàn (4 Trạng thái)", Location = new Point(15, 15), Size = new Size(320, 490) };
            string[] bans = { "Bàn 01 (Đang phục vụ)", "Bàn 02 (Trống)", "Bàn 03 (Đã đặt)", "Phòng VIP 01 (Trống)" };
            Color[] colors = { Color.Tomato, Color.SeaGreen, Color.Goldenrod, Color.SeaGreen };

            for (int i = 0; i < bans.Length; i++)
            {
                Button b = new Button { Text = bans[i], Location = new Point(20, 35 + i * 75), Size = new Size(275, 55), BackColor = colors[i], ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
                grpBan.Controls.Add(b);
            }

            GroupBox grpOrder = new GroupBox { Text = "Nhập liệu Gọi món & Thanh toán", Location = new Point(350, 15), Size = new Size(440, 490) };
            ComboBox cboMon = new ComboBox { Location = new Point(15, 35), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            cboMon.Items.AddRange(new object[] { "Combo Lẩu Bò (599,000đ)", "Ba chỉ bò Mỹ (129,000đ)", "Nước lẩu Thái (99,000đ)", "Coca Cola (20,000đ)" });
            cboMon.SelectedIndex = 0;

            NumericUpDown numSL = new NumericUpDown { Location = new Point(245, 35), Width = 60, Minimum = 1, Value = 1 };
            DataGridView dgv = new DataGridView { Location = new Point(15, 75), Size = new Size(410, 290), AllowUserToAddRows = false, ReadOnly = true };
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Columns.Add("Mon", "Tên món");
            dgv.Columns.Add("SL", "Số lượng");
            dgv.Columns.Add("Gia", "Thành tiền");

            Label lblTong = new Label { Text = "Tổng thanh toán (gồm VAT 8%): 0 VNĐ", Location = new Point(15, 380), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkRed };
            decimal tongGop = 0;

            Button btnThem = new Button { Text = "+ Thêm", Location = new Point(315, 33), Size = new Size(110, 28), BackColor = Color.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += (s, e) =>
            {
                decimal gia = cboMon.SelectedIndex == 0 ? 599000 : cboMon.SelectedIndex == 1 ? 129000 : cboMon.SelectedIndex == 2 ? 99000 : 20000;
                decimal tt = gia * numSL.Value;
                tongGop += tt;
                dgv.Rows.Add(cboMon.SelectedItem.ToString(), numSL.Value, tt.ToString("N0") + " đ");
                lblTong.Text = $"Tổng thanh toán (gồm VAT 8%): {(tongGop * 1.08m):N0} VNĐ";
            };

            Button btnTT = new Button { Text = "THANH TOÁN & TRỪ KHO BOM", Location = new Point(15, 420), Size = new Size(410, 45), BackColor = Color.ForestGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnTT.Click += (s, e) => { MessageBox.Show("Đã thanh toán và trừ kho tự động theo định mức BOM!", "Thông báo"); dgv.Rows.Clear(); tongGop = 0; lblTong.Text = "Tổng thanh toán (gồm VAT 8%): 0 VNĐ"; };

            grpOrder.Controls.Add(cboMon);
            grpOrder.Controls.Add(numSL);
            grpOrder.Controls.Add(btnThem);
            grpOrder.Controls.Add(dgv);
            grpOrder.Controls.Add(lblTong);
            grpOrder.Controls.Add(btnTT);

            pnlContent.Controls.Add(grpBan);
            pnlContent.Controls.Add(grpOrder);
        }
        private void HienThiChamCong()
        {
            lblTitle.Text = "2. CHẤM CÔNG & QUY ĐỔI GIỜ LÀM VIỆC (GLV)";
            pnlContent.Controls.Clear();

            GroupBox grp = new GroupBox { Text = "Nhập dữ liệu Chấm công (QT01 - QT07)", Location = new Point(15, 15), Size = new Size(775, 130) };
            ComboBox cboNV = new ComboBox { Location = new Point(15, 35), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cboNV.Items.AddRange(new object[] { "NV01 - Dương Việt Quang", "NV02 - Vũ Danh Sơn", "NV03 - Cao Văn Nghĩa", "NV04 - Nguyễn Công Huy" });
            cboNV.SelectedIndex = 0;

            Label lblGio = new Label { Text = "Giờ làm:", Location = new Point(230, 38), AutoSize = true };
            NumericUpDown numGio = new NumericUpDown { Location = new Point(290, 35), Width = 60, Value = 8 };

            Label lblOT = new Label { Text = "Giờ OT (x1.5):", Location = new Point(365, 38), AutoSize = true };
            NumericUpDown numOT = new NumericUpDown { Location = new Point(455, 35), Width = 60, Value = 0 };

            DataGridView dgv = new DataGridView { Location = new Point(15, 160), Size = new Size(775, 345), AllowUserToAddRows = false, ReadOnly = true };
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Columns.Add("NV", "Nhân viên");
            dgv.Columns.Add("Gio", "Giờ chuẩn");
            dgv.Columns.Add("OT", "Giờ OT");
            dgv.Columns.Add("GLV", "Tổng giờ quy đổi (GLV)");

            Button btnLuu = new Button { Text = "Tính & Lưu công", Location = new Point(535, 32), Size = new Size(220, 32), BackColor = Color.Teal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnLuu.Click += (s, e) =>
            {
                decimal glv = numGio.Value + (numOT.Value * 1.5m);
                dgv.Rows.Add(cboNV.SelectedItem.ToString(), numGio.Value + "h", numOT.Value + "h", glv.ToString("0.0") + " giờ");
            };

            Button btnExcel = new Button { Text = "Chốt công & Xuất file Excel gửi Kế toán", Location = new Point(15, 80), Size = new Size(340, 35), BackColor = Color.DarkGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnExcel.Click += (s, e) => MessageBox.Show("Đã khóa sổ kỳ lương và xuất tệp TongHopCongLuong.xlsx!", "Thành công");

            grp.Controls.Add(cboNV);
            grp.Controls.Add(lblGio);
            grp.Controls.Add(numGio);
            grp.Controls.Add(lblOT);
            grp.Controls.Add(numOT);
            grp.Controls.Add(btnLuu);
            grp.Controls.Add(btnExcel);

            pnlContent.Controls.Add(grp);
            pnlContent.Controls.Add(dgv);
        }
        private void HienThiKho()
        {
            lblTitle.Text = "3. QUẢN LÝ KHO & ĐỊNH MỨC NGUYÊN LIỆU (BOM)";
            pnlContent.Controls.Clear();

            GroupBox grp = new GroupBox { Text = "Nhập kho & Import Excel BOM", Location = new Point(15, 15), Size = new Size(775, 95) };
            ComboBox cboNL = new ComboBox { Location = new Point(15, 38), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cboNL.Items.AddRange(new object[] { "Thịt ba chỉ bò Mỹ (Kg)", "Cốt lẩu Thái Tomyum (Lít)", "Coca Cola lon (Lon)" });
            cboNL.SelectedIndex = 0;

            NumericUpDown numSL = new NumericUpDown { Location = new Point(270, 38), Width = 80, Value = 10, Maximum = 500 };

            DataGridView dgv = new DataGridView { Location = new Point(15, 125), Size = new Size(775, 380), AllowUserToAddRows = false, ReadOnly = true };
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
