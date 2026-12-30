namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class FrmChamCong : Form
    {
        // Năm sinh đã nhập của từng nhân viên
        string[] namSinh = { "", "", "", "" };

        public FrmChamCong()
        {
            InitializeComponent();
            cboNV.SelectedIndex = 0;
        }

        private void cboNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMaNV.Text = $"NV{cboNV.SelectedIndex + 1:00}";
            txtNamSinh.Text = namSinh[cboNV.SelectedIndex];
        }

        private void txtNamSinh_TextChanged(object sender, EventArgs e)
        {
            LocKyTu.ChiSo(txtNamSinh);
            namSinh[cboNV.SelectedIndex] = txtNamSinh.Text;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int namMax = DateTime.Now.Year - 15;
            if (!int.TryParse(txtNamSinh.Text, out int nam) || nam < 1950 || nam > namMax)
            {
                MessageBox.Show($"Năm sinh phải từ 1950 đến {namMax}!");
                txtNamSinh.Focus();
                return;
            }
            dgv.Rows.Add(txtMaNV.Text, cboNV.Text, nam, numGio.Value, numOT.Value, numGio.Value + numOT.Value * 1.5m);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã chốt công kỳ và xuất file Excel gửi Kế toán!");
        }

        private void FrmChamCong_Load(object sender, EventArgs e)
        {

        }
    }
}
