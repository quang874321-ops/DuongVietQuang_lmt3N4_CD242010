namespace DuongVietQuang_lmt3N4_CD242010
{
    partial class FrmKhoBOM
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
            this.lblNL = new System.Windows.Forms.Label();
            this.cboNL = new System.Windows.Forms.ComboBox();
            this.lblSL = new System.Windows.Forms.Label();
            this.numSL = new System.Windows.Forms.NumericUpDown();
            this.btnNhap = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.colNL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBOM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNL
            // 
            this.lblNL.Location = new System.Drawing.Point(12, 17);
            this.lblNL.Name = "lblNL";
            this.lblNL.Size = new System.Drawing.Size(75, 16);
            this.lblNL.Text = "Nguyên liệu:";
            this.lblNL.AutoSize = true;
            this.lblNL.TabIndex = 0;
            // 
            // cboNL
            // 
            this.cboNL.Location = new System.Drawing.Point(110, 13);
            this.cboNL.Name = "cboNL";
            this.cboNL.Size = new System.Drawing.Size(240, 24);
            this.cboNL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNL.Items.AddRange(new object[] { "Thịt ba chỉ bò Mỹ (Kg)", "Cốt lẩu Thái Tomyum (Lít)", "Coca Cola lon (Lon)" });
            this.cboNL.TabIndex = 1;
            // 
            // lblSL
            // 
            this.lblSL.Location = new System.Drawing.Point(365, 17);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(75, 16);
            this.lblSL.Text = "Số lượng:";
            this.lblSL.AutoSize = true;
            this.lblSL.TabIndex = 2;
            // 
            // numSL
            // 
            this.numSL.Location = new System.Drawing.Point(440, 14);
            this.numSL.Name = "numSL";
            this.numSL.Size = new System.Drawing.Size(80, 22);
            this.numSL.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numSL.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numSL.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numSL.TabIndex = 3;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(535, 11);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(100, 27);
            this.btnNhap.Text = "Nhập kho";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            this.btnNhap.TabIndex = 4;
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(645, 11);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 27);
            this.btnExcel.Text = "Import Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            this.btnExcel.TabIndex = 5;
            // 
            // dgv
            // 
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colNL, this.colSL, this.colBOM });
            this.dgv.Location = new System.Drawing.Point(12, 50);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(836, 388);
            this.dgv.AllowUserToAddRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Anchor = (((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.TabIndex = 6;
            // 
            // colNL
            // 
            this.colNL.HeaderText = "Nguyên liệu";
            this.colNL.Name = "colNL";
            this.colNL.ReadOnly = true;
            // 
            // colSL
            // 
            this.colSL.HeaderText = "Số lượng tồn";
            this.colSL.Name = "colSL";
            this.colSL.ReadOnly = true;
            // 
            // colBOM
            // 
            this.colBOM.HeaderText = "Định mức tiêu hao (BOM)";
            this.colBOM.Name = "colBOM";
            this.colBOM.ReadOnly = true;
            // 
            // FrmKhoBOM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 450);
            this.Controls.Add(this.lblNL);
            this.Controls.Add(this.cboNL);
            this.Controls.Add(this.lblSL);
            this.Controls.Add(this.numSL);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.dgv);
            this.Name = "FrmKhoBOM";
            this.Text = "Kho và BOM";
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNL;
        private System.Windows.Forms.ComboBox cboNL;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.NumericUpDown numSL;
        private System.Windows.Forms.Button btnNhap;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBOM;
    }
}
