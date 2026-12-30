namespace DuongVietQuang_lmt3N4_CD242010
{
    partial class FrmChamCong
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
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblNV = new System.Windows.Forms.Label();
            this.cboNV = new System.Windows.Forms.ComboBox();
            this.lblNam = new System.Windows.Forms.Label();
            this.txtNamSinh = new System.Windows.Forms.TextBox();
            this.lblGio = new System.Windows.Forms.Label();
            this.numGio = new System.Windows.Forms.NumericUpDown();
            this.lblOT = new System.Windows.Forms.Label();
            this.numOT = new System.Windows.Forms.NumericUpDown();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGLV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numGio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new System.Drawing.Point(12, 17);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(51, 16);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã NV:";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(95, 13);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.Size = new System.Drawing.Size(80, 22);
            this.txtMaNV.TabIndex = 1;
            // 
            // lblNV
            // 
            this.lblNV.AutoSize = true;
            this.lblNV.Location = new System.Drawing.Point(190, 17);
            this.lblNV.Name = "lblNV";
            this.lblNV.Size = new System.Drawing.Size(70, 16);
            this.lblNV.TabIndex = 2;
            this.lblNV.Text = "Nhân viên:";
            // 
            // cboNV
            // 
            this.cboNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNV.Items.AddRange(new object[] {
            "Dương Việt Quang",
            "Vũ Danh Sơn",
            "Cao Văn Nghĩa",
            "Nguyễn Công Huy"});
            this.cboNV.Location = new System.Drawing.Point(270, 13);
            this.cboNV.Name = "cboNV";
            this.cboNV.Size = new System.Drawing.Size(220, 24);
            this.cboNV.TabIndex = 3;
            this.cboNV.SelectedIndexChanged += new System.EventHandler(this.cboNV_SelectedIndexChanged);
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Location = new System.Drawing.Point(505, 17);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(66, 16);
            this.lblNam.TabIndex = 4;
            this.lblNam.Text = "Năm sinh:";
            // 
            // txtNamSinh
            // 
            this.txtNamSinh.Location = new System.Drawing.Point(585, 13);
            this.txtNamSinh.MaxLength = 4;
            this.txtNamSinh.Name = "txtNamSinh";
            this.txtNamSinh.Size = new System.Drawing.Size(80, 22);
            this.txtNamSinh.TabIndex = 5;
            this.txtNamSinh.TextChanged += new System.EventHandler(this.txtNamSinh_TextChanged);
            // 
            // lblGio
            // 
            this.lblGio.AutoSize = true;
            this.lblGio.Location = new System.Drawing.Point(12, 52);
            this.lblGio.Name = "lblGio";
            this.lblGio.Size = new System.Drawing.Size(56, 16);
            this.lblGio.TabIndex = 6;
            this.lblGio.Text = "Giờ làm:";
            // 
            // numGio
            // 
            this.numGio.Location = new System.Drawing.Point(95, 49);
            this.numGio.Name = "numGio";
            this.numGio.Size = new System.Drawing.Size(80, 22);
            this.numGio.TabIndex = 7;
            this.numGio.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // lblOT
            // 
            this.lblOT.AutoSize = true;
            this.lblOT.Location = new System.Drawing.Point(190, 52);
            this.lblOT.Name = "lblOT";
            this.lblOT.Size = new System.Drawing.Size(53, 16);
            this.lblOT.TabIndex = 8;
            this.lblOT.Text = "Giờ OT:";
            // 
            // numOT
            // 
            this.numOT.Location = new System.Drawing.Point(270, 49);
            this.numOT.Name = "numOT";
            this.numOT.Size = new System.Drawing.Size(60, 22);
            this.numOT.TabIndex = 9;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(350, 46);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(90, 27);
            this.btnLuu.TabIndex = 10;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(450, 46);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(100, 27);
            this.btnExcel.TabIndex = 11;
            this.btnExcel.Text = "Xuất Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colNV,
            this.colNam,
            this.colGio,
            this.colOT,
            this.colGLV});
            this.dgv.Location = new System.Drawing.Point(12, 85);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 51;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(836, 353);
            this.dgv.TabIndex = 12;
            // 
            // colMa
            // 
            this.colMa.HeaderText = "Mã NV";
            this.colMa.MinimumWidth = 6;
            this.colMa.Name = "colMa";
            this.colMa.ReadOnly = true;
            // 
            // colNV
            // 
            this.colNV.HeaderText = "Nhân viên";
            this.colNV.MinimumWidth = 6;
            this.colNV.Name = "colNV";
            this.colNV.ReadOnly = true;
            // 
            // colNam
            // 
            this.colNam.HeaderText = "Năm sinh";
            this.colNam.MinimumWidth = 6;
            this.colNam.Name = "colNam";
            this.colNam.ReadOnly = true;
            // 
            // colGio
            // 
            this.colGio.HeaderText = "Giờ chuẩn";
            this.colGio.MinimumWidth = 6;
            this.colGio.Name = "colGio";
            this.colGio.ReadOnly = true;
            // 
            // colOT
            // 
            this.colOT.HeaderText = "Giờ OT (x1.5)";
            this.colOT.MinimumWidth = 6;
            this.colOT.Name = "colOT";
            this.colOT.ReadOnly = true;
            // 
            // colGLV
            // 
            this.colGLV.HeaderText = "Tổng giờ quy đổi (GLV)";
            this.colGLV.MinimumWidth = 6;
            this.colGLV.Name = "colGLV";
            this.colGLV.ReadOnly = true;
            // 
            // FrmChamCong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 450);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.txtMaNV);
            this.Controls.Add(this.lblNV);
            this.Controls.Add(this.cboNV);
            this.Controls.Add(this.lblNam);
            this.Controls.Add(this.txtNamSinh);
            this.Controls.Add(this.lblGio);
            this.Controls.Add(this.numGio);
            this.Controls.Add(this.lblOT);
            this.Controls.Add(this.numOT);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.dgv);
            this.Name = "FrmChamCong";
            this.Text = "Chấm công";
            this.Load += new System.EventHandler(this.FrmChamCong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaNV;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.ComboBox cboNV;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.TextBox txtNamSinh;
        private System.Windows.Forms.Label lblGio;
        private System.Windows.Forms.NumericUpDown numGio;
        private System.Windows.Forms.Label lblOT;
        private System.Windows.Forms.NumericUpDown numOT;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGLV;
    }
}
