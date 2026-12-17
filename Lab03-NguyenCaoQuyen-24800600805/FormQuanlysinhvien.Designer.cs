namespace Lab03_NguyenCaoQuyen_24800600805
{
    partial class FormQuanlysinhvien
    {
        
            /// <summary>
            ///  Required designer variable.
            /// </summary>
            private System.ComponentModel.IContainer components = null;

            /// <summary>
            ///  Clean up any resources being used.
            /// </summary>
            /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            txtDiemTB = new TextBox();
            cboKhoa = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            btnThem = new Button();
            button2 = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label7 = new Label();
            dgvSinhVien = new DataGridView();
            colMssv = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colNgaySinh = new DataGridViewTextBoxColumn();
            colGioiTinh = new DataGridViewTextBoxColumn();
            colKhoa = new DataGridViewTextBoxColumn();
            colDiemTB = new DataGridViewTextBoxColumn();
            txtTimKiem = new TextBox();
            dgv = new DataGridView();
            colMSV = new DataGridViewTextBoxColumn();
            colTen = new DataGridViewTextBoxColumn();
            colNgay = new DataGridViewTextBoxColumn();
            colGioi = new DataGridViewTextBoxColumn();
            colKhoa_ = new DataGridViewTextBoxColumn();
            colDiem = new DataGridViewTextBoxColumn();
            lblTongSV = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtDiemTB);
            groupBox1.Controls.Add(cboKhoa);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(rdoNu);
            groupBox1.Controls.Add(rdoNam);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(txtMaSV);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(534, 163);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sinh viên";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(400, 102);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(73, 23);
            txtDiemTB.TabIndex = 7;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật công trình", "Ngôn ngữ Anh", "Dược" });
            cboKhoa.Location = new Point(55, 128);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(121, 23);
            cboKhoa.TabIndex = 6;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(50, 84);
            dtpNgaySinh.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(200, 23);
            dtpNgaySinh.TabIndex = 5;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(291, 106);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 4;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(234, 108);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(256, 41);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(100, 23);
            txtHoTen.TabIndex = 2;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(55, 36);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(100, 23);
            txtMaSV.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 131);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 0;
            label3.Text = "Khoa";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 81);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 0;
            label2.Text = "Ngày Sinh";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(338, 108);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 0;
            label6.Text = "Điểm TB:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(173, 110);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 0;
            label5.Text = "Giới Tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(190, 44);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 0;
            label4.Text = "Họ và Tên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 44);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã SV:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 192, 0);
            btnThem.Location = new Point(27, 194);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSeaGreen;
            button2.Location = new Point(146, 194);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "Cập nhật";
            button2.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(192, 0, 0);
            btnXoa.Location = new Point(259, 194);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 23);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.Location = new Point(377, 194);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 23);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(27, 238);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 2;
            label7.Text = "Tìm kiếm";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeight = 29;
            dgvSinhVien.Location = new Point(0, 0);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(240, 150);
            dgvSinhVien.TabIndex = 0;
            // 
            // colMssv
            // 
            colMssv.HeaderText = "Mã SV";
            colMssv.MinimumWidth = 6;
            colMssv.Name = "colMssv";
            colMssv.Width = 125;
            // 
            // colHoTen
            // 
            colHoTen.HeaderText = "Họ và Tên";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            colHoTen.Width = 125;
            // 
            // colNgaySinh
            // 
            colNgaySinh.HeaderText = "Ngày Sinh";
            colNgaySinh.MinimumWidth = 6;
            colNgaySinh.Name = "colNgaySinh";
            colNgaySinh.Width = 125;
            // 
            // colGioiTinh
            // 
            colGioiTinh.HeaderText = "Giới Tính";
            colGioiTinh.MinimumWidth = 6;
            colGioiTinh.Name = "colGioiTinh";
            colGioiTinh.Width = 125;
            // 
            // colKhoa
            // 
            colKhoa.HeaderText = "Khoa";
            colKhoa.MinimumWidth = 6;
            colKhoa.Name = "colKhoa";
            colKhoa.Width = 125;
            // 
            // colDiemTB
            // 
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.MinimumWidth = 6;
            colDiemTB.Name = "colDiemTB";
            colDiemTB.Width = 125;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(97, 235);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập Mã SV hoặc Họ Tên";
            txtTimKiem.Size = new Size(165, 23);
            txtTimKiem.TabIndex = 4;
            // 
            // dgv
            // 
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = SystemColors.Control;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Columns.AddRange(new DataGridViewColumn[] { colMSV, colTen, colNgay, colGioi, colKhoa_, colDiem });
            dgv.Location = new Point(27, 268);
            dgv.Margin = new Padding(3, 2, 3, 2);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.Size = new Size(519, 141);
            dgv.TabIndex = 5;
            // 
            // colMSV
            // 
            colMSV.HeaderText = "Mã SV";
            colMSV.MinimumWidth = 6;
            colMSV.Name = "colMSV";
            // 
            // colTen
            // 
            colTen.HeaderText = "Họ và Tên";
            colTen.MinimumWidth = 6;
            colTen.Name = "colTen";
            // 
            // colNgay
            // 
            colNgay.HeaderText = "Ngày sinh";
            colNgay.MinimumWidth = 6;
            colNgay.Name = "colNgay";
            // 
            // colGioi
            // 
            colGioi.HeaderText = "Giới Tính";
            colGioi.MinimumWidth = 6;
            colGioi.Name = "colGioi";
            // 
            // colKhoa_
            // 
            colKhoa_.HeaderText = "Khoa";
            colKhoa_.MinimumWidth = 6;
            colKhoa_.Name = "colKhoa_";
            // 
            // colDiem
            // 
            colDiem.HeaderText = "Điểm tb";
            colDiem.MinimumWidth = 6;
            colDiem.Name = "colDiem";
            // 
            // lblTongSV
            // 
            lblTongSV.AutoSize = true;
            lblTongSV.ForeColor = Color.MediumTurquoise;
            lblTongSV.Location = new Point(27, 420);
            lblTongSV.Name = "lblTongSV";
            lblTongSV.Size = new Size(17, 15);
            lblTongSV.TabIndex = 6;
            lblTongSV.Text = "\"\"";
            // 
            // FormQuanlysinhvien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTongSV);
            Controls.Add(dgv);
            Controls.Add(txtTimKiem);
            Controls.Add(label7);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(button2);
            Controls.Add(btnThem);
            Controls.Add(groupBox1);
            Name = "FormQuanlysinhvien";
            Text = "Quản lý sinh viên";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
            private DateTimePicker dateTimePicker1;
            private Button btnThem;
            private RadioButton radioButton2;
            private RadioButton radioButton1;
            private TextBox textBox2;
            private TextBox textBox1;
            private Label label3;
            private Label label2;
            private Label label6;
            private TextBox txtMaSV;
            private TextBox txtHoTen;
            private RadioButton rdoNam;
            private RadioButton rdoNu;
            private Label label5;
            private Label label4;
            private Label label1;
            private ComboBox comboBox1;
            private Button button1;
            private Button button2;
            private Button btnXoa;
            private Button button3;
            private Button btnLamMoi;
            private Label label7;
            private DataGridView dataGridView1;
            private DataGridViewTextBoxColumn colMssv;
            private DataGridViewTextBoxColumn colHoTen;
            private DataGridViewTextBoxColumn colNgaySinh;
            private DataGridViewTextBoxColumn colGioiTinh;
            private DataGridViewTextBoxColumn colKhoa;
            private DataGridViewTextBoxColumn colDiemTB;
            private TextBox txtDiemTB;
            private ComboBox cboKhoa;
            private DateTimePicker dtpNgaySinh;
            private TextBox txtTimKiem;
            private DataGridView dgv;
            private DataGridView dgvSinhVien;
            private DataGridViewTextBoxColumn colMSV;
            private DataGridViewTextBoxColumn colTen;
            private DataGridViewTextBoxColumn colNgay;
            private DataGridViewTextBoxColumn colGioi;
            private DataGridViewTextBoxColumn colKhoa_;
            private DataGridViewTextBoxColumn colDiem;
            private Label lblTongSV;
        }
}
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        

        #endregion
    
