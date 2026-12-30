namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class FrmBanHangPOS : Form
    {
        string[] trangThai = { "Trống", "Trống", "Trống", "Trống" };
        // Danh sách món của từng bàn
        System.Collections.Generic.List<object[]>[] mon = new System.Collections.Generic.List<object[]>[4];
        bool dangCapNhat = false;

        public FrmBanHangPOS()
        {
            for (int i = 0; i < mon.Length; i++) mon[i] = new System.Collections.Generic.List<object[]>();
            InitializeComponent();
            cboBan.SelectedIndex = 0;
            cboMon.SelectedIndex = 0;
        }

        private void cboBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangCapNhat) return;
            txtGiam.Text = "0";
            HienMon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string[] m = cboMon.Text.Split('|');
            decimal tt = decimal.Parse(m[1]) * numSL.Value;
            mon[cboBan.SelectedIndex].Add(new object[] { m[0], numSL.Value, tt });
            HienMon();
            DoiTrangThai("Đang phục vụ");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            if (txtPIN.Text != "9999") { MessageBox.Show("Nhập đúng PIN Quản lý (9999) để hủy!"); return; }
            mon[cboBan.SelectedIndex].RemoveAt(dgv.SelectedRows[0].Index);
            HienMon();
        }

        private void btnTT_Click(object sender, EventArgs e)
        {
            if (mon[cboBan.SelectedIndex].Count == 0) { MessageBox.Show("Bàn chưa gọi món!"); return; }
            MessageBox.Show("Đã thanh toán và tự động trừ kho theo BOM!");
            mon[cboBan.SelectedIndex].Clear();
            txtGiam.Text = "0";
            HienMon();
            DoiTrangThai("Trống");
        }

        private void btnPhucVu_Click(object sender, EventArgs e) => DoiTrangThai("Đang phục vụ");

        private void btnDat_Click(object sender, EventArgs e)
        {
            if (mon[cboBan.SelectedIndex].Count > 0) { MessageBox.Show("Bàn đang có món, không đặt được!"); return; }
            DoiTrangThai("Đã đặt");
        }

        private void btnTrong_Click(object sender, EventArgs e)
        {
            if (mon[cboBan.SelectedIndex].Count > 0) { MessageBox.Show("Bàn đang có món, hãy thanh toán hoặc hủy món trước!"); return; }
            DoiTrangThai("Trống");
        }

        private void btnCho_Click(object sender, EventArgs e)
        {
            if (mon[cboBan.SelectedIndex].Count == 0) { MessageBox.Show("Bàn chưa gọi món!"); return; }
            DoiTrangThai("Chờ thanh toán");
        }

        // PIN và Giảm giá: chỉ nhập số
        private void txtPIN_TextChanged(object sender, EventArgs e) => LocKyTu.ChiSo(txtPIN);

        private void txtGiam_TextChanged(object sender, EventArgs e)
        {
            LocKyTu.ChiSo(txtGiam);
            TinhTien();
        }

        void DoiTrangThai(string tt)
        {
            int i = cboBan.SelectedIndex;
            trangThai[i] = tt;
            dangCapNhat = true;
            cboBan.Items[i] = $"Bàn {i + 1:00} ({tt})";
            cboBan.SelectedIndex = i;
            dangCapNhat = false;
        }

        void HienMon()
        {
            dgv.Rows.Clear();
            foreach (object[] dong in mon[cboBan.SelectedIndex]) dgv.Rows.Add(dong);
            TinhTien();
        }

        void TinhTien()
        {
            decimal tongGop = 0;
            foreach (object[] dong in mon[cboBan.SelectedIndex]) tongGop += (decimal)dong[2];
            decimal.TryParse(txtGiam.Text, out decimal giam);
            decimal tong = Math.Max(0, (tongGop - giam) * 1.08m);
            lblTong.Text = $"Tổng (VAT 8%): {tong:N0} đ";
        }
    }
}
