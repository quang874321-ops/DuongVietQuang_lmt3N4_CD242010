namespace DuongVietQuang_lmt3N4_CD242010
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            cboRole.SelectedIndex = 0;
        }

        // Tài khoản: chỉ nhập chữ
        private void txtUser_TextChanged(object sender, EventArgs e) => LocKyTu.ChiChu(txtUser);

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Hide();
            FrmMain f = new FrmMain(txtUser.Text, cboRole.Text);
            f.FormClosed += (s2, e2) => Close();
            f.Show();
        }
    }
}
