namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class FrmMain : Form
    {
        public FrmMain(string user, string role)
        {
            InitializeComponent();
            lblDangTruc.Text = $"Đang trực: {user} ({role})";
        }

        private void mnuDangXuat_Click(object sender, EventArgs e) => Application.Restart();
        private void mnuThoat_Click(object sender, EventArgs e) => Close();
        private void mnuKho_Click(object sender, EventArgs e) => MoForm(new FrmKhoBOM());
        private void mnuBanHang_Click(object sender, EventArgs e) => MoForm(new FrmBanHangPOS());
        private void mnuChamCong_Click(object sender, EventArgs e) => MoForm(new FrmChamCong());

        void MoForm(Form f)
        {
            foreach (Form con in MdiChildren) con.Close();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }
    }
}
