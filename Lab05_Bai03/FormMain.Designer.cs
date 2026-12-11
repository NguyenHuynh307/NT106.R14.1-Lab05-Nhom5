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
    private TextBox txtEmail = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnTogglePwd = null!;
    private Label lblProtocol = null!;
    private ComboBox cboProtocol = null!;
    private Label lblLimit = null!;
    private NumericUpDown numLimit = null!;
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
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnTogglePwd = new Button();
        lblProtocol = new Label();
        cboProtocol = new ComboBox();
        lblLimit = new Label();
        numLimit = new NumericUpDown();
        btnLogin = new Button();
        pnlListCard = new Panel();
        lblListHeader = new Label();
        lvEmails = new ListView();
        colSubject = new ColumnHeader();
        colFrom = new ColumnHeader();
        colDate = new ColumnHeader();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)numLimit).BeginInit();
        pnlHeader.SuspendLayout();
        pnlTotalStat.SuspendLayout();
        pnlRecentStat.SuspendLayout();
        pnlAuthCard.SuspendLayout();
        pnlListCard.SuspendLayout();
        SuspendLayout();

        pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlHeader.BackColor = Color.FromArgb(250, 246, 245);
        pnlHeader.Location = new Point(20, 14);
        pnlHeader.Size = new Size(920, 74);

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

        pnlTotalStat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlTotalStat.BackColor = Color.FromArgb(246, 233, 236);
        pnlTotalStat.Location = new Point(668, 10);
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
        pnlRecentStat.Location = new Point(798, 10);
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

        pnlAuthCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlAuthCard.BackColor = Color.White;
        pnlAuthCard.Location = new Point(20, 96);
        pnlAuthCard.Size = new Size(920, 114);

        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(31, 26, 28);
        lblEmail.Location = new Point(18, 16);
        lblEmail.Text = "Email *";

        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(18, 37);
        txtEmail.PlaceholderText = "Nhập địa chỉ Gmail của bạn";
        txtEmail.Size = new Size(275, 25);

        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(31, 26, 28);
        lblPassword.Location = new Point(310, 16);
        lblPassword.Text = "App Password *";

        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(310, 37);
        txtPassword.PlaceholderText = "Mã ứng dụng 16 ký tự";
        txtPassword.Size = new Size(215, 25);
        txtPassword.UseSystemPasswordChar = true;

        btnTogglePwd.BackColor = Color.FromArgb(246, 233, 236);
        btnTogglePwd.FlatAppearance.BorderColor = Color.FromArgb(234, 224, 223);
        btnTogglePwd.FlatStyle = FlatStyle.Flat;
        btnTogglePwd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnTogglePwd.ForeColor = Color.FromArgb(122, 22, 49);
        btnTogglePwd.Location = new Point(529, 37);
        btnTogglePwd.Size = new Size(50, 25);
        btnTogglePwd.Text = "Hiện";
        btnTogglePwd.UseVisualStyleBackColor = false;
        btnTogglePwd.Click += btnTogglePwd_Click;

        lblProtocol.AutoSize = true;
        lblProtocol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblProtocol.ForeColor = Color.FromArgb(31, 26, 28);
        lblProtocol.Location = new Point(596, 16);
        lblProtocol.Text = "Giao thức";

        cboProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProtocol.FlatStyle = FlatStyle.Flat;
        cboProtocol.Font = new Font("Segoe UI", 9.5F);
        cboProtocol.Items.AddRange(new object[]
        {
            "POP3 (pop.gmail.com:995)",
            "IMAP (imap.gmail.com:993)"
        });
        cboProtocol.Location = new Point(596, 37);
        cboProtocol.Size = new Size(210, 24);

        lblLimit.AutoSize = true;
        lblLimit.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLimit.ForeColor = Color.FromArgb(31, 26, 28);
        lblLimit.Location = new Point(820, 16);
        lblLimit.Text = "Số thư";

        numLimit.BorderStyle = BorderStyle.FixedSingle;
        numLimit.Font = new Font("Segoe UI", 9.5F);
        numLimit.Location = new Point(820, 37);
        numLimit.Maximum = 100;
        numLimit.Minimum = 1;
        numLimit.Size = new Size(78, 24);
        numLimit.Value = 20;

        btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogin.BackColor = Color.FromArgb(122, 22, 49);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(738, 70);
        btnLogin.Size = new Size(160, 34);
        btnLogin.Text = "Đăng nhập  →";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        pnlAuthCard.Controls.Add(btnLogin);
        pnlAuthCard.Controls.Add(numLimit);
        pnlAuthCard.Controls.Add(lblLimit);
        pnlAuthCard.Controls.Add(cboProtocol);
        pnlAuthCard.Controls.Add(lblProtocol);
        pnlAuthCard.Controls.Add(btnTogglePwd);
        pnlAuthCard.Controls.Add(txtPassword);
        pnlAuthCard.Controls.Add(lblPassword);
        pnlAuthCard.Controls.Add(txtEmail);
        pnlAuthCard.Controls.Add(lblEmail);

        pnlListCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlListCard.BackColor = Color.White;
        pnlListCard.Location = new Point(20, 222);
        pnlListCard.Size = new Size(920, 348);

        lblListHeader.AutoSize = true;
        lblListHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblListHeader.ForeColor = Color.FromArgb(31, 26, 28);
        lblListHeader.Location = new Point(16, 12);
        lblListHeader.Text = "Danh sách thư đến";

        colSubject.Text = "Tiêu đề (Subject)";
        colSubject.Width = 390;
        colFrom.Text = "Người gửi (From)";
        colFrom.Width = 315;
        colDate.Text = "Thời gian";
        colDate.Width = 175;

        lvEmails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lvEmails.BorderStyle = BorderStyle.FixedSingle;
        lvEmails.Columns.AddRange(new[] { colSubject, colFrom, colDate });
        lvEmails.FullRowSelect = true;
        lvEmails.GridLines = false;
        lvEmails.Location = new Point(16, 40);
        lvEmails.Size = new Size(888, 292);
        lvEmails.UseCompatibleStateImageBehavior = false;
        lvEmails.View = View.Details;
        lvEmails.DoubleClick += lvEmails_DoubleClick;

        pnlListCard.Controls.Add(lvEmails);
        pnlListCard.Controls.Add(lblListHeader);

        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = false;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Color.FromArgb(111, 98, 102);
        lblStatus.Location = new Point(22, 578);
        lblStatus.Size = new Size(916, 22);
        lblStatus.Text = "Sẵn sàng. Nhập Email và Gmail App Password rồi bấm Đăng nhập.";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 246, 245);
        ClientSize = new Size(960, 610);
        Controls.Add(lblStatus);
        Controls.Add(pnlListCard);
        Controls.Add(pnlAuthCard);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(940, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab 5 - Bài 03: Đọc Mail (POP3 / IMAP)";
        ((System.ComponentModel.ISupportInitialize)numLimit).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlTotalStat.ResumeLayout(false);
        pnlRecentStat.ResumeLayout(false);
        pnlAuthCard.ResumeLayout(false);
        pnlAuthCard.PerformLayout();
        pnlListCard.ResumeLayout(false);
        pnlListCard.PerformLayout();
        ResumeLayout(false);
    }
}
