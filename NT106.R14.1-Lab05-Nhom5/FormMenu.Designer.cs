namespace NT106_Lab05_Menu;

partial class FormMenu
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Button btnBai01 = null!;
    private Button btnBai02 = null!;
    private Button btnBai03 = null!;
    private Button btnBai04 = null!;
    private Button btnBai05 = null!;
    private Button btnBai06 = null!;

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
        lblTitle = new Label();
        btnBai01 = new Button();
        btnBai02 = new Button();
        btnBai03 = new Button();
        btnBai04 = new Button();
        btnBai05 = new Button();
        btnBai06 = new Button();
        SuspendLayout();

        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 18);
        lblTitle.Size = new Size(440, 36);
        lblTitle.Text = "NT106.R14.1 - Lab 5 (Nhóm 5)";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        var buttons = new (Button btn, string text, int y, EventHandler handler)[]
        {
            (btnBai01, "Bài 01 - Gửi Mail (SMTP)", 75, btnBai01_Click),
            (btnBai02, "Bài 02 - Đọc Mail (IMAP)", 125, btnBai02_Click),
            (btnBai03, "Bài 03 - Đọc Mail (POP3)", 175, btnBai03_Click),
            (btnBai04, "Bài 04 - Quản lý phòng vé v5", 225, btnBai04_Click),
            (btnBai05, "Bài 05 - Hôm nay ăn gì? v5", 275, btnBai05_Click),
            (btnBai06, "Bài 06 - Email Client (IMAP/SMTP)", 325, btnBai06_Click),
        };

        foreach (var (btn, text, y, handler) in buttons)
        {
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.Location = new Point(60, y);
            btn.Size = new Size(360, 38);
            btn.Text = text;
            btn.UseVisualStyleBackColor = true;
            btn.Click += handler;
            Controls.Add(btn);
        }

        Controls.Add(lblTitle);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 395);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NT106 Lab 5 - Menu Nhóm 5";
        ResumeLayout(false);
    }
}
