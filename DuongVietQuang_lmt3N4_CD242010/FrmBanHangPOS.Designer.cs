namespace DuongVietQuang_lmt3N4_CD242010
{
    partial class FrmBanHangPOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBan = new System.Windows.Forms.Label();
            this.cboBan = new System.Windows.Forms.ComboBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.cboMon = new System.Windows.Forms.ComboBox();
            this.lblSL = new System.Windows.Forms.Label();
            this.numSL = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblPIN = new System.Windows.Forms.Label();
            this.txtPIN = new System.Windows.Forms.TextBox();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblGiam = new System.Windows.Forms.Label();
            this.txtGiam = new System.Windows.Forms.TextBox();
            this.btnTT = new System.Windows.Forms.Button();
            this.lblTong = new System.Windows.Forms.Label();
            this.btnPhucVu = new System.Windows.Forms.Button();
            this.btnDat = new System.Windows.Forms.Button();
            this.btnTrong = new System.Windows.Forms.Button();
            this.btnCho = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBan
            // 
            this.lblBan.Location = new System.Drawing.Point(12, 17);
            this.lblBan.Name = "lblBan";
            this.lblBan.Size = new System.Drawing.Size(75, 16);
            this.lblBan.Text = "Bàn:";
            this.lblBan.AutoSize = true;
            this.lblBan.TabIndex = 0;
            // 
            // cboBan
            // 
            this.cboBan.Location = new System.Drawing.Point(60, 13);
            this.cboBan.Name = "cboBan";
            this.cboBan.Size = new System.Drawing.Size(220, 24);
            this.cboBan.SelectedIndexChanged += new System.EventHandler(this.cboBan_SelectedIndexChanged);
            this.cboBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBan.Items.AddRange(new object[] { "Bàn 01 (Trống)", "Bàn 02 (Trống)", "Bàn 03 (Trống)", "Bàn 04 (Trống)" });
            this.cboBan.TabIndex = 1;
            // 
            // lblMon
            // 
            this.lblMon.Location = new System.Drawing.Point(300, 17);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(75, 16);
            this.lblMon.Text = "Món:";
            this.lblMon.AutoSize = true;
            this.lblMon.TabIndex = 2;
            // 
            // cboMon
            // 
            this.cboMon.Location = new System.Drawing.Point(345, 13);
            this.cboMon.Name = "cboMon";
            this.cboMon.Size = new System.Drawing.Size(220, 24);
            this.cboMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMon.Items.AddRange(new object[] { "Combo Lẩu Bò|599000", "Ba chỉ bò Mỹ|129000", "Nước lẩu Thái|99000", "Coca Cola|20000" });
            this.cboMon.TabIndex = 3;
            // 
            // lblSL
            // 
            this.lblSL.Location = new System.Drawing.Point(580, 17);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(75, 16);
            this.lblSL.Text = "SL:";
            this.lblSL.AutoSize = true;
            this.lblSL.TabIndex = 4;
            // 
            // numSL
            // 
            this.numSL.Location = new System.Drawing.Point(610, 14);
            this.numSL.Name = "numSL";
            this.numSL.Size = new System.Drawing.Size(60, 22);
            this.numSL.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSL.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numSL.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSL.TabIndex = 5;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(685, 11);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 27);
            this.btnThem.Text = "Thêm món";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnThem.TabIndex = 6;
            // 
            // lblPIN
            // 
            this.lblPIN.Location = new System.Drawing.Point(12, 52);
            this.lblPIN.Name = "lblPIN";
            this.lblPIN.Size = new System.Drawing.Size(75, 16);
            this.lblPIN.Text = "PIN:";
            this.lblPIN.AutoSize = true;
            this.lblPIN.TabIndex = 7;
            // 
            // txtPIN
            // 
            this.txtPIN.Location = new System.Drawing.Point(60, 49);
            this.txtPIN.Name = "txtPIN";
            this.txtPIN.Size = new System.Drawing.Size(70, 22);
            this.txtPIN.PasswordChar = '*';
            this.txtPIN.TextChanged += new System.EventHandler(this.txtPIN_TextChanged);
            this.txtPIN.TabIndex = 8;
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(140, 46);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 27);
            this.btnHuy.Text = "Hủy món";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            this.btnHuy.TabIndex = 9;
            // 
            // lblGiam
            // 
            this.lblGiam.Location = new System.Drawing.Point(260, 52);
            this.lblGiam.Name = "lblGiam";
            this.lblGiam.Size = new System.Drawing.Size(75, 16);
            this.lblGiam.Text = "Giảm giá:";
            this.lblGiam.AutoSize = true;
            this.lblGiam.TabIndex = 10;
            // 
            // txtGiam
            // 
            this.txtGiam.Location = new System.Drawing.Point(335, 49);
            this.txtGiam.Name = "txtGiam";
            this.txtGiam.Size = new System.Drawing.Size(90, 22);
            this.txtGiam.Text = "0";
            this.txtGiam.TextChanged += new System.EventHandler(this.txtGiam_TextChanged);
            this.txtGiam.MaxLength = 12;
            this.txtGiam.TabIndex = 11;
            // 
            // btnTT
            // 
            this.btnTT.Location = new System.Drawing.Point(440, 46);
            this.btnTT.Name = "btnTT";
            this.btnTT.Size = new System.Drawing.Size(100, 27);
            this.btnTT.Text = "Thanh toán";
            this.btnTT.UseVisualStyleBackColor = true;
            this.btnTT.Click += new System.EventHandler(this.btnTT_Click);
            this.btnTT.TabIndex = 12;
            // 
            // lblTong
            // 
            this.lblTong.Location = new System.Drawing.Point(560, 52);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(75, 16);
            this.lblTong.Text = "Tổng (VAT 8%): 0 đ";
            this.lblTong.AutoSize = true;
            this.lblTong.TabIndex = 13;
            // 
            // btnPhucVu
            // 
            this.btnPhucVu.Location = new System.Drawing.Point(60, 81);
            this.btnPhucVu.Name = "btnPhucVu";
            this.btnPhucVu.Size = new System.Drawing.Size(100, 27);
            this.btnPhucVu.Text = "Phục vụ";
            this.btnPhucVu.UseVisualStyleBackColor = true;
            this.btnPhucVu.Click += new System.EventHandler(this.btnPhucVu_Click);
            this.btnPhucVu.TabIndex = 14;
            // 
            // btnDat
            // 
            this.btnDat.Location = new System.Drawing.Point(170, 81);
            this.btnDat.Name = "btnDat";
            this.btnDat.Size = new System.Drawing.Size(100, 27);
            this.btnDat.Text = "Đã đặt";
            this.btnDat.UseVisualStyleBackColor = true;
            this.btnDat.Click += new System.EventHandler(this.btnDat_Click);
            this.btnDat.TabIndex = 15;
            // 
            // btnTrong
            // 
            this.btnTrong.Location = new System.Drawing.Point(280, 81);
            this.btnTrong.Name = "btnTrong";
            this.btnTrong.Size = new System.Drawing.Size(100, 27);
            this.btnTrong.Text = "Trống";
            this.btnTrong.UseVisualStyleBackColor = true;
            this.btnTrong.Click += new System.EventHandler(this.btnTrong_Click);
            this.btnTrong.TabIndex = 16;
            // 
            // btnCho
            // 
            this.btnCho.Location = new System.Drawing.Point(390, 81);
            this.btnCho.Name = "btnCho";
            this.btnCho.Size = new System.Drawing.Size(130, 27);
            this.btnCho.Text = "Chờ thanh toán";
            this.btnCho.UseVisualStyleBackColor = true;
            this.btnCho.Click += new System.EventHandler(this.btnCho_Click);
            this.btnCho.TabIndex = 17;
            // 
            // dgv
            // 
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTen, this.colSL, this.colTien });
            this.dgv.Location = new System.Drawing.Point(12, 120);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(836, 318);
            this.dgv.AllowUserToAddRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Anchor = (((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.TabIndex = 18;
            // 
            // colTen
            // 
            this.colTen.HeaderText = "Tên món";
            this.colTen.Name = "colTen";
            this.colTen.ReadOnly = true;
            // 
            // colSL
            // 
            this.colSL.HeaderText = "SL";
            this.colSL.Name = "colSL";
            this.colSL.ReadOnly = true;
            // 
            // colTien
            // 
            this.colTien.HeaderText = "Thành tiền";
            this.colTien.Name = "colTien";
            this.colTien.ReadOnly = true;
            // 
            // FrmBanHangPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 450);
            this.Controls.Add(this.lblBan);
            this.Controls.Add(this.cboBan);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.cboMon);
            this.Controls.Add(this.lblSL);
            this.Controls.Add(this.numSL);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblPIN);
            this.Controls.Add(this.txtPIN);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblGiam);
            this.Controls.Add(this.txtGiam);
            this.Controls.Add(this.btnTT);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.btnPhucVu);
            this.Controls.Add(this.btnDat);
            this.Controls.Add(this.btnTrong);
            this.Controls.Add(this.btnCho);
            this.Controls.Add(this.dgv);
            this.Name = "FrmBanHangPOS";
            this.Text = "Bán hàng";
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBan;
        private System.Windows.Forms.ComboBox cboBan;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.ComboBox cboMon;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.NumericUpDown numSL;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblPIN;
        private System.Windows.Forms.TextBox txtPIN;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblGiam;
        private System.Windows.Forms.TextBox txtGiam;
        private System.Windows.Forms.Button btnTT;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Button btnPhucVu;
        private System.Windows.Forms.Button btnDat;
        private System.Windows.Forms.Button btnTrong;
        private System.Windows.Forms.Button btnCho;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTien;
    }
}
