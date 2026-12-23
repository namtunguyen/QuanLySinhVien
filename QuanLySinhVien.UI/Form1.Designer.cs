namespace QuanLySinhVien.UI
{
    partial class Form1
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
            btnThem = new Button();
            btnLocDat = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnTaiLai = new Button();
            txtDiem = new TextBox();
            txtHoTen = new TextBox();
            dgvSinhVien = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblTrangThai = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // btnThem
            // 
            btnThem.Location = new Point(100, 123);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLocDat
            // 
            btnLocDat.Location = new Point(560, 123);
            btnLocDat.Name = "btnLocDat";
            btnLocDat.Size = new Size(94, 29);
            btnLocDat.TabIndex = 13;
            btnLocDat.Text = "Lọc đạt";
            btnLocDat.UseVisualStyleBackColor = true;
            btnLocDat.Click += btnLocDat_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(200, 123);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 2;
            btnSua.Text = "sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(306, 123);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(406, 123);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(135, 29);
            btnTaiLai.TabIndex = 4;
            btnTaiLai.Text = "tai lai sv";
            btnTaiLai.UseVisualStyleBackColor = true;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // txtDiem
            // 
            txtDiem.Location = new Point(455, 97);
            txtDiem.Name = "txtDiem";
            txtDiem.Size = new Size(86, 27);
            txtDiem.TabIndex = 5;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(170, 93);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(194, 27);
            txtHoTen.TabIndex = 6;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(100, 159);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(441, 188);
            dgvSinhVien.TabIndex = 7;
            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(258, 38);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F);
            label2.Location = new Point(136, 11);
            label2.Name = "label2";
            label2.Size = new Size(327, 54);
            label2.TabIndex = 9;
            label2.Text = "Quản lý sinh viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(100, 93);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 10;
            label3.Text = "họ tên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(406, 97);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 11;
            label4.Text = "diểm";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(352, 380);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(50, 20);
            lblTrangThai.TabIndex = 12;
            lblTrangThai.Text = "label5";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTrangThai);
            Controls.Add(btnLocDat);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtHoTen);
            Controls.Add(txtDiem);
            Controls.Add(btnTaiLai);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnThem;
        private Button btnLocDat;
        private Button btnSua;
        private Button btnXoa;
        private Button btnTaiLai;
        private TextBox txtDiem;
        private TextBox txtHoTen;
        private DataGridView dgvSinhVien;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblTrangThai;
    }
}
