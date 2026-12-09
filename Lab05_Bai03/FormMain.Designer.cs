#nullable enable
namespace Lab05_Bai03;

partial class FormMain
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlHeader = null!;
    private Panel pnlAccentBar = null!;
    private Label lblBrandTag = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel pnlTotalStat = null!;
    private Label lblTotalTitle = null!;
    private Label lblTotalValue = null!;
    private Panel pnlRecentStat = null!;
    private Label lblRecentTitle = null!;
    private Label lblRecentValue = null!;
    private Panel pnlAuthCard = null!;
    private Label lblEmail = null!;
    private Panel pnlEmailWrap = null!;
    private Label lblEmailIcon = null!;
    private TextBox txtEmail = null!;
    private Label lblPassword = null!;
    private Panel pnlPwdWrap = null!;
    private Label lblPwdIcon = null!;
    private TextBox txtPassword = null!;
    private Button btnTogglePwd = null!;
    private Label lblProtocol = null!;
    private Panel pnlProtoWrap = null!;
    private Button btnPop3 = null!;
    private Button btnImap = null!;
    private Label lblLimit = null!;
    private Panel pnlLimitWrap = null!;
    private Button btnMinus = null!;
    private Label lblLimitVal = null!;
    private Button btnPlus = null!;
    private Button btnLogin = null!;
    private Panel pnlListCard = null!;
    private Label lblListHeader = null!;
    private ListView lvEmails = null!;
    private ColumnHeader colSubject = null!;
    private ColumnHeader colFrom = null!;
    private ColumnHeader colDate = null!;
    private Label lblStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        pnlAccentBar = new Panel();
        lblBrandTag = new Label();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlTotalStat = new Panel();
        lblTotalTitle = new Label();
        lblTotalValue = new Label();
        pnlRecentStat = new Panel();
        lblRecentTitle = new Label();
        lblRecentValue = new Label();
        pnlAuthCard = new Panel();
        lblEmail = new Label();
        pnlEmailWrap = new Panel();
        lblEmailIcon = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        pnlPwdWrap = new Panel();
        lblPwdIcon = new Label();
        txtPassword = new TextBox();
        btnTogglePwd = new Button();
        lblProtocol = new Label();
        pnlProtoWrap = new Panel();
        btnPop3 = new Button();
        btnImap = new Button();
        lblLimit = new Label();
        pnlLimitWrap = new Panel();
        btnMinus = new Button();
        lblLimitVal = new Label();
        btnPlus = new Button();
        btnLogin = new Button();
        pnlListCard = new Panel();
        lblListHeader = new Label();
        lvEmails = new ListView();
        colSubject = new ColumnHeader();
        colFrom = new ColumnHeader();
        colDate = new ColumnHeader();
        lblStatus = new Label();
        pnlHeader.SuspendLayout();
        pnlTotalStat.SuspendLayout();
        pnlRecentStat.SuspendLayout();
        pnlAuthCard.SuspendLayout();
        pnlEmailWrap.SuspendLayout();
        pnlPwdWrap.SuspendLayout();
        pnlProtoWrap.SuspendLayout();
        pnlLimitWrap.SuspendLayout();
        pnlListCard.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlHeader.BackColor = Color.FromArgb(250, 246, 245);
        pnlHeader.Location = new Point(20, 14);
        pnlHeader.Size = new Size(1060, 74);

        pnlAccentBar.BackColor = Color.FromArgb(122, 22, 49);
        pnlAccentBar.Location = new Point(0, 6);
        pnlAccentBar.Size = new Size(5, 58);

        lblBrandTag.AutoSize = true;
        lblBrandTag.BackColor = Color.FromArgb(246, 233, 236);
        lblBrandTag.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblBrandTag.ForeColor = Color.FromArgb(122, 22, 49);
        lblBrandTag.Location = new Point(16, 4);
        lblBrandTag.Padding = new Padding(6, 2, 6, 2);
        lblBrandTag.Text = "NT106 LAB 5  •  BÀI 03";

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(31, 26, 28);
        lblTitle.Location = new Point(14, 24);
        lblTitle.Text = "Đọc hộp thư Email (POP3 / IMAP)";

        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(111, 98, 102);
        lblSubtitle.Location = new Point(16, 54);
        lblSubtitle.Text = "Xác thực an toàn bằng Gmail App Password qua kết nối SSL/TLS (MailKit)";

        // Stat pills
        pnlTotalStat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlTotalStat.BackColor = Color.FromArgb(246, 233, 236);
        pnlTotalStat.Location = new Point(808, 10);
        pnlTotalStat.Size = new Size(118, 56);

        lblTotalTitle.AutoSize = false;
        lblTotalTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblTotalTitle.ForeColor = Color.FromArgb(111, 98, 102);
        lblTotalTitle.Location = new Point(8, 7);
        lblTotalTitle.Size = new Size(102, 16);
        lblTotalTitle.Text = "TỔNG THƯ";
        lblTotalTitle.TextAlign = ContentAlignment.MiddleCenter;

        lblTotalValue.AutoSize = false;
        lblTotalValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTotalValue.ForeColor = Color.FromArgb(122, 22, 49);
        lblTotalValue.Location = new Point(8, 24);
        lblTotalValue.Size = new Size(102, 28);
        lblTotalValue.Text = "0";
        lblTotalValue.TextAlign = ContentAlignment.MiddleCenter;

        pnlTotalStat.Controls.Add(lblTotalTitle);
        pnlTotalStat.Controls.Add(lblTotalValue);

        pnlRecentStat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlRecentStat.BackColor = Color.FromArgb(246, 233, 236);
        pnlRecentStat.Location = new Point(938, 10);
        pnlRecentStat.Size = new Size(122, 56);

        lblRecentTitle.AutoSize = false;
        lblRecentTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblRecentTitle.ForeColor = Color.FromArgb(111, 98, 102);
        lblRecentTitle.Location = new Point(6, 7);
        lblRecentTitle.Size = new Size(110, 16);
        lblRecentTitle.Text = "RECENT / ĐÃ TẢI";
        lblRecentTitle.TextAlign = ContentAlignment.MiddleCenter;

        lblRecentValue.AutoSize = false;
        lblRecentValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblRecentValue.ForeColor = Color.FromArgb(122, 22, 49);
        lblRecentValue.Location = new Point(6, 24);
        lblRecentValue.Size = new Size(110, 28);
        lblRecentValue.Text = "0";
        lblRecentValue.TextAlign = ContentAlignment.MiddleCenter;

        pnlRecentStat.Controls.Add(lblRecentTitle);
        pnlRecentStat.Controls.Add(lblRecentValue);

        pnlHeader.Controls.Add(pnlRecentStat);
        pnlHeader.Controls.Add(pnlTotalStat);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblBrandTag);
        pnlHeader.Controls.Add(pnlAccentBar);

        // pnlAuthCard
        pnlAuthCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlAuthCard.BackColor = Color.White;
        pnlAuthCard.Location = new Point(20, 96);
        pnlAuthCard.Size = new Size(1060, 98);

        // Email với icon ✉
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(31, 26, 28);
        lblEmail.Location = new Point(18, 14);
        lblEmail.Text = "Email *";

        pnlEmailWrap.BackColor = Color.White;
        pnlEmailWrap.Location = new Point(18, 38);
        pnlEmailWrap.Size = new Size(275, 42);

        lblEmailIcon.AutoSize = false;
        lblEmailIcon.Font = new Font("Segoe UI Symbol", 11F);
        lblEmailIcon.ForeColor = Color.FromArgb(135, 118, 123);
        lblEmailIcon.Location = new Point(10, 10);
        lblEmailIcon.Size = new Size(22, 22);
        lblEmailIcon.Text = "✉";
        lblEmailIcon.TextAlign = ContentAlignment.MiddleCenter;

        txtEmail.BackColor = Color.White;
        txtEmail.BorderStyle = BorderStyle.None;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.ForeColor = Color.FromArgb(31, 26, 28);
        txtEmail.Location = new Point(36, 11);
        txtEmail.PlaceholderText = "Nhập địa chỉ Gmail của bạn";
        txtEmail.Size = new Size(228, 20);
        pnlEmailWrap.Controls.Add(txtEmail);
        pnlEmailWrap.Controls.Add(lblEmailIcon);

        // App Password với icon khóa & nút Hiện bên trong
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(31, 26, 28);
        lblPassword.Location = new Point(308, 14);
        lblPassword.Text = "App Password *";

        pnlPwdWrap.BackColor = Color.White;
        pnlPwdWrap.Location = new Point(308, 38);
        pnlPwdWrap.Size = new Size(268, 42);

        lblPwdIcon.AutoSize = false;
        lblPwdIcon.Font = new Font("Segoe UI Symbol", 10.5F);
        lblPwdIcon.ForeColor = Color.FromArgb(135, 118, 123);
        lblPwdIcon.Location = new Point(10, 10);
        lblPwdIcon.Size = new Size(22, 22);
        lblPwdIcon.Text = "🔒";
        lblPwdIcon.TextAlign = ContentAlignment.MiddleCenter;

        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.None;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.ForeColor = Color.FromArgb(31, 26, 28);
        txtPassword.Location = new Point(36, 11);
        txtPassword.PlaceholderText = "Mã ứng dụng 16 ký tự";
        txtPassword.Size = new Size(168, 20);
        txtPassword.UseSystemPasswordChar = true;

        btnTogglePwd.BackColor = Color.FromArgb(246, 233, 236);
        btnTogglePwd.Cursor = Cursors.Hand;
        btnTogglePwd.FlatAppearance.BorderSize = 0;
        btnTogglePwd.FlatStyle = FlatStyle.Flat;
        btnTogglePwd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnTogglePwd.ForeColor = Color.FromArgb(122, 22, 49);
        btnTogglePwd.Location = new Point(210, 8);
        btnTogglePwd.Size = new Size(50, 26);
        btnTogglePwd.Text = "Hiện";
        btnTogglePwd.UseVisualStyleBackColor = false;
        btnTogglePwd.Click += btnTogglePwd_Click;

        pnlPwdWrap.Controls.Add(btnTogglePwd);
        pnlPwdWrap.Controls.Add(txtPassword);
        pnlPwdWrap.Controls.Add(lblPwdIcon);

        // Giao thức dạng Segmented Toggle (POP3 | IMAP) kiểu Cineplex
        lblProtocol.AutoSize = true;
        lblProtocol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblProtocol.ForeColor = Color.FromArgb(31, 26, 28);
        lblProtocol.Location = new Point(590, 14);
        lblProtocol.Text = "Giao thức";

        pnlProtoWrap.BackColor = Color.FromArgb(248, 241, 243);
        pnlProtoWrap.Location = new Point(590, 38);
        pnlProtoWrap.Size = new Size(176, 42);

        btnPop3.Cursor = Cursors.Hand;
        btnPop3.FlatAppearance.BorderSize = 0;
        btnPop3.FlatStyle = FlatStyle.Flat;
        btnPop3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPop3.Location = new Point(4, 4);
        btnPop3.Size = new Size(82, 34);
        btnPop3.Text = "POP3";
        btnPop3.UseVisualStyleBackColor = false;
        btnPop3.Click += btnPop3_Click;

        btnImap.Cursor = Cursors.Hand;
        btnImap.FlatAppearance.BorderSize = 0;
        btnImap.FlatStyle = FlatStyle.Flat;
        btnImap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnImap.Location = new Point(90, 4);
        btnImap.Size = new Size(82, 34);
        btnImap.Text = "IMAP";
        btnImap.UseVisualStyleBackColor = false;
        btnImap.Click += btnImap_Click;

        pnlProtoWrap.Controls.Add(btnPop3);
        pnlProtoWrap.Controls.Add(btnImap);

        // Số thư dạng Stepper (- 20 +) giống Cineplex
        lblLimit.AutoSize = true;
        lblLimit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLimit.ForeColor = Color.FromArgb(31, 26, 28);
        lblLimit.Location = new Point(780, 14);
        lblLimit.Text = "Số thư";

        pnlLimitWrap.BackColor = Color.White;
        pnlLimitWrap.Location = new Point(780, 38);
        pnlLimitWrap.Size = new Size(116, 42);

        btnMinus.BackColor = Color.FromArgb(246, 233, 236);
        btnMinus.Cursor = Cursors.Hand;
        btnMinus.FlatAppearance.BorderSize = 0;
        btnMinus.FlatStyle = FlatStyle.Flat;
        btnMinus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnMinus.ForeColor = Color.FromArgb(122, 22, 49);
        btnMinus.Location = new Point(6, 7);
        btnMinus.Size = new Size(28, 28);
        btnMinus.Text = "−";
        btnMinus.UseVisualStyleBackColor = false;
        btnMinus.Click += btnMinus_Click;

        lblLimitVal.AutoSize = false;
        lblLimitVal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblLimitVal.ForeColor = Color.FromArgb(31, 26, 28);
        lblLimitVal.Location = new Point(36, 7);
        lblLimitVal.Size = new Size(44, 28);
        lblLimitVal.Text = "20";
        lblLimitVal.TextAlign = ContentAlignment.MiddleCenter;

        btnPlus.BackColor = Color.FromArgb(246, 233, 236);
        btnPlus.Cursor = Cursors.Hand;
        btnPlus.FlatAppearance.BorderSize = 0;
        btnPlus.FlatStyle = FlatStyle.Flat;
        btnPlus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnPlus.ForeColor = Color.FromArgb(122, 22, 49);
        btnPlus.Location = new Point(82, 7);
        btnPlus.Size = new Size(28, 28);
        btnPlus.Text = "+";
        btnPlus.UseVisualStyleBackColor = false;
        btnPlus.Click += btnPlus_Click;

        pnlLimitWrap.Controls.Add(btnPlus);
        pnlLimitWrap.Controls.Add(lblLimitVal);
        pnlLimitWrap.Controls.Add(btnMinus);

        // Nút Đăng nhập bo tròn cùng hàng
        btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogin.BackColor = Color.FromArgb(122, 22, 49);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(910, 38);
        btnLogin.Size = new Size(134, 42);
        btnLogin.Text = "Đăng nhập  →";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        pnlAuthCard.Controls.Add(btnLogin);
        pnlAuthCard.Controls.Add(pnlLimitWrap);
        pnlAuthCard.Controls.Add(lblLimit);
        pnlAuthCard.Controls.Add(pnlProtoWrap);
        pnlAuthCard.Controls.Add(lblProtocol);
        pnlAuthCard.Controls.Add(pnlPwdWrap);
        pnlAuthCard.Controls.Add(lblPassword);
        pnlAuthCard.Controls.Add(pnlEmailWrap);
        pnlAuthCard.Controls.Add(lblEmail);

        // pnlListCard
        pnlListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlListCard.BackColor = Color.White;
        pnlListCard.Location = new Point(20, 208);
        pnlListCard.Size = new Size(1060, 382);

        lblListHeader.AutoSize = true;
        lblListHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblListHeader.ForeColor = Color.FromArgb(31, 26, 28);
        lblListHeader.Location = new Point(16, 12);
        lblListHeader.Text = "Danh sách thư đến";

        colSubject.Text = "Tiêu đề (Subject)";
        colSubject.Width = 460;
        colFrom.Text = "Người gửi (From)";
        colFrom.Width = 350;
        colDate.Text = "Thời gian";
        colDate.Width = 185;

        lvEmails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lvEmails.BorderStyle = BorderStyle.FixedSingle;
        lvEmails.Columns.AddRange(new[] { colSubject, colFrom, colDate });
        lvEmails.FullRowSelect = true;
        lvEmails.GridLines = false;
        lvEmails.Location = new Point(16, 40);
        lvEmails.Size = new Size(1028, 326);
        lvEmails.UseCompatibleStateImageBehavior = false;
        lvEmails.View = View.Details;
        lvEmails.DoubleClick += lvEmails_DoubleClick;

        pnlListCard.Controls.Add(lvEmails);
        pnlListCard.Controls.Add(lblListHeader);

        // lblStatus
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = false;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(111, 98, 102);
        lblStatus.Location = new Point(22, 598);
        lblStatus.Size = new Size(1056, 22);
        lblStatus.Text = "Sẵn sàng. Nhập Email và Gmail App Password rồi bấm Đăng nhập.";

        // FormMain
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 246, 245);
        ClientSize = new Size(1100, 630);
        Controls.Add(lblStatus);
        Controls.Add(pnlListCard);
        Controls.Add(pnlAuthCard);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1080, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab 5 - Bài 03: Đọc Mail (POP3 / IMAP)";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlTotalStat.ResumeLayout(false);
        pnlRecentStat.ResumeLayout(false);
        pnlAuthCard.ResumeLayout(false);
        pnlAuthCard.PerformLayout();
        pnlEmailWrap.ResumeLayout(false);
        pnlEmailWrap.PerformLayout();
        pnlPwdWrap.ResumeLayout(false);
        pnlPwdWrap.PerformLayout();
        pnlProtoWrap.ResumeLayout(false);
        pnlLimitWrap.ResumeLayout(false);
        pnlListCard.ResumeLayout(false);
        pnlListCard.PerformLayout();
        ResumeLayout(false);
    }
}
