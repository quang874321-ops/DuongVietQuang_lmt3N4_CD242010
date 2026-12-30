namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class FrmKhoBOM : Form
    {
        public FrmKhoBOM()
        {
            InitializeComponent();
            cboNL.SelectedIndex = 0;
            dgv.Rows.Add("Thịt ba chỉ bò Mỹ (Kg)", "40 Kg", "0.2 Kg / 1 đĩa");
            dgv.Rows.Add("Cốt lẩu Thái Tomyum (Lít)", "50 Lít", "1.5 Lít / 1 nồi");
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            dgv.Rows.Add(cboNL.Text, numSL.Value, "Phiếu nhập mới");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã nhập định mức BOM từ file Excel!");
        }
    }
}
