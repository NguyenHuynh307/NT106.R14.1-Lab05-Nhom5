namespace Lab05_Bai05
{
    partial class FormCNThemMonAn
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
            lblTitle = new Label();
            grpThongTinMon = new GroupBox();
            picPreview = new PictureBox();
            btnChonAnh = new Button();
            txtDuongDanAnh = new TextBox();
            lblHinhAnh = new Label();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtDiaChi = new TextBox();
            lblDiaChi = new Label();
            numGia = new NumericUpDown();
            lblGia = new Label();
            txtTenMon = new TextBox();
            lblTenMon = new Label();
            grpEmailDongGop = new GroupBox();
            chkGuiAnDanh = new CheckBox();
            btnTaiEmail = new Button();
            btnGuiEmail = new Button();
            txtAppPassword = new TextBox();
            lblAppPassword = new Label();
            txtEmailNhan = new TextBox();
            lblEmailNhan = new Label();
            btnClear = new Button();
            btnLuu = new Button();
            grpThongTinMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGia).BeginInit();
            grpEmailDongGop.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(204, 65, 65);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(540, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÊM MÓN ĂN MỚI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTinMon
            // 
            grpThongTinMon.Controls.Add(picPreview);
            grpThongTinMon.Controls.Add(btnChonAnh);
            grpThongTinMon.Controls.Add(txtDuongDanAnh);
            grpThongTinMon.Controls.Add(lblHinhAnh);
            grpThongTinMon.Controls.Add(txtMoTa);
            grpThongTinMon.Controls.Add(lblMoTa);
            grpThongTinMon.Controls.Add(txtDiaChi);
            grpThongTinMon.Controls.Add(lblDiaChi);
            grpThongTinMon.Controls.Add(numGia);
            grpThongTinMon.Controls.Add(lblGia);
            grpThongTinMon.Controls.Add(txtTenMon);
            grpThongTinMon.Controls.Add(lblTenMon);
            grpThongTinMon.Font = new Font("Segoe UI", 9F);
            grpThongTinMon.Location = new Point(18, 56);
            grpThongTinMon.Name = "grpThongTinMon";
            grpThongTinMon.Size = new Size(504, 412);
            grpThongTinMon.TabIndex = 1;
            grpThongTinMon.TabStop = false;
            grpThongTinMon.Text = "Thông tin món ăn";
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(116, 258);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(276, 140);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 11;
            picPreview.TabStop = false;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Location = new Point(400, 221);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(86, 29);
            btnChonAnh.TabIndex = 10;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // txtDuongDanAnh
            // 
            txtDuongDanAnh.BackColor = SystemColors.Window;
            txtDuongDanAnh.ForeColor = SystemColors.WindowText;
            txtDuongDanAnh.Location = new Point(116, 222);
            txtDuongDanAnh.Name = "txtDuongDanAnh";
            txtDuongDanAnh.Size = new Size(276, 27);
            txtDuongDanAnh.TabIndex = 9;
            // 
            // lblHinhAnh
            // 
            lblHinhAnh.AutoSize = true;
            lblHinhAnh.Location = new Point(16, 226);
            lblHinhAnh.Name = "lblHinhAnh";
            lblHinhAnh.Size = new Size(68, 20);
            lblHinhAnh.TabIndex = 8;
            lblHinhAnh.Text = "Hình ảnh";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(116, 148);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(370, 62);
            txtMoTa.TabIndex = 7;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(16, 152);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(48, 20);
            lblMoTa.TabIndex = 6;
            lblMoTa.Text = "Mô tả";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(116, 108);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(370, 27);
            txtDiaChi.TabIndex = 5;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(16, 112);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(55, 20);
            lblDiaChi.TabIndex = 4;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // numGia
            // 
            numGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            numGia.Location = new Point(116, 68);
            numGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGia.Name = "numGia";
            numGia.Size = new Size(180, 27);
            numGia.TabIndex = 3;
            numGia.ThousandsSeparator = true;
            // 
            // lblGia
            // 
            lblGia.AutoSize = true;
            lblGia.Location = new Point(16, 72);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(76, 20);
            lblGia.TabIndex = 2;
            lblGia.Text = "Giá (VNĐ)";
            // 
            // txtTenMon
            // 
            txtTenMon.Location = new Point(116, 28);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(370, 27);
            txtTenMon.TabIndex = 1;
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Location = new Point(16, 32);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(66, 20);
            lblTenMon.TabIndex = 0;
            lblTenMon.Text = "Tên món";
            // 
            // grpEmailDongGop
            // 
            grpEmailDongGop.Controls.Add(chkGuiAnDanh);
            grpEmailDongGop.Controls.Add(btnTaiEmail);
            grpEmailDongGop.Controls.Add(btnGuiEmail);
            grpEmailDongGop.Controls.Add(txtAppPassword);
            grpEmailDongGop.Controls.Add(lblAppPassword);
            grpEmailDongGop.Controls.Add(txtEmailNhan);
            grpEmailDongGop.Controls.Add(lblEmailNhan);
            grpEmailDongGop.Font = new Font("Segoe UI", 9F);
            grpEmailDongGop.Location = new Point(18, 476);
            grpEmailDongGop.Name = "grpEmailDongGop";
            grpEmailDongGop.Size = new Size(504, 152);
            grpEmailDongGop.TabIndex = 2;
            grpEmailDongGop.TabStop = false;
            grpEmailDongGop.Text = "Đóng góp và Đồng bộ qua Email";
            // 
            // chkGuiAnDanh
            // 
            chkGuiAnDanh.AutoSize = true;
            chkGuiAnDanh.Location = new Point(116, 104);
            chkGuiAnDanh.Name = "chkGuiAnDanh";
            chkGuiAnDanh.Size = new Size(218, 24);
            chkGuiAnDanh.TabIndex = 6;
            chkGuiAnDanh.Text = "Gửi ẩn danh (không Display Name)";
            chkGuiAnDanh.UseVisualStyleBackColor = true;
            // 
            // btnTaiEmail
            // 
            btnTaiEmail.Location = new Point(402, 63);
            btnTaiEmail.Name = "btnTaiEmail";
            btnTaiEmail.Size = new Size(84, 29);
            btnTaiEmail.TabIndex = 5;
            btnTaiEmail.Text = "Tải Mail";
            btnTaiEmail.UseVisualStyleBackColor = true;
            btnTaiEmail.Click += btnTaiEmail_Click;
            // 
            // btnGuiEmail
            // 
            btnGuiEmail.Location = new Point(316, 63);
            btnGuiEmail.Name = "btnGuiEmail";
            btnGuiEmail.Size = new Size(80, 29);
            btnGuiEmail.TabIndex = 4;
            btnGuiEmail.Text = "Gửi Mail";
            btnGuiEmail.UseVisualStyleBackColor = true;
            btnGuiEmail.Click += btnGuiEmail_Click;
            // 
            // txtAppPassword
            // 
            txtAppPassword.Location = new Point(116, 64);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.PasswordChar = '*';
            txtAppPassword.PlaceholderText = "Mật khẩu ứng dụng 16 ký tự";
            txtAppPassword.Size = new Size(192, 27);
            txtAppPassword.TabIndex = 3;
            // 
            // lblAppPassword
            // 
            lblAppPassword.AutoSize = true;
            lblAppPassword.Location = new Point(16, 68);
            lblAppPassword.Name = "lblAppPassword";
            lblAppPassword.Size = new Size(102, 20);
            lblAppPassword.TabIndex = 2;
            lblAppPassword.Text = "App Password";
            // 
            // txtEmailNhan
            // 
            txtEmailNhan.Location = new Point(116, 28);
            txtEmailNhan.Name = "txtEmailNhan";
            txtEmailNhan.PlaceholderText = "mailbox@gmail.com";
            txtEmailNhan.Size = new Size(370, 27);
            txtEmailNhan.TabIndex = 1;
            // 
            // lblEmailNhan
            // 
            lblEmailNhan.AutoSize = true;
            lblEmailNhan.Location = new Point(16, 32);
            lblEmailNhan.Name = "lblEmailNhan";
            lblEmailNhan.Size = new Size(82, 20);
            lblEmailNhan.TabIndex = 0;
            lblEmailNhan.Text = "Email nhận";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(324, 638);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 40);
            btnClear.TabIndex = 3;
            btnClear.Text = "Xóa";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(255, 228, 181);
            btnLuu.FlatAppearance.BorderColor = Color.FromArgb(235, 185, 110);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.FromArgb(120, 65, 15);
            btnLuu.Location = new Point(428, 638);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 40);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // FormCNThemMonAn
            // 
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 690);
            Controls.Add(btnLuu);
            Controls.Add(btnClear);
            Controls.Add(grpEmailDongGop);
            Controls.Add(grpThongTinMon);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCNThemMonAn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm món ăn";
            grpThongTinMon.ResumeLayout(false);
            grpThongTinMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGia).EndInit();
            grpEmailDongGop.ResumeLayout(false);
            grpEmailDongGop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpThongTinMon;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.NumericUpDown numGia;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblHinhAnh;
        private System.Windows.Forms.TextBox txtDuongDanAnh;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.GroupBox grpEmailDongGop;
        private System.Windows.Forms.CheckBox chkGuiAnDanh;
        private System.Windows.Forms.Label lblEmailNhan;
        private System.Windows.Forms.TextBox txtEmailNhan;
        private System.Windows.Forms.Label lblAppPassword;
        private System.Windows.Forms.TextBox txtAppPassword;
        private System.Windows.Forms.Button btnGuiEmail;
        private System.Windows.Forms.Button btnTaiEmail;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLuu;
    }
}