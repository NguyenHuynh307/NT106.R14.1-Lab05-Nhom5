using Lab05_Bai04.Services;
using Lab05_Bai04.UI;

namespace Lab05_Bai04;

public class FormSmtpConfig : Form
{
    private readonly SmtpConfig _config;
    private TextBox _txtSender = null!;
    private TextBox _txtPassword = null!;
    private ComboBox _cboPort = null!;

    private int Px(int logicalPixels) => LogicalToDeviceUnits(logicalPixels);

    public FormSmtpConfig(SmtpConfig config)
    {
        _config = config;
        BuildUi();
    }

    private void BuildUi()
    {
        Text = "Cấu hình Gmail SMTP (Gửi vé điện tử)";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Theme.PageBg;
        Font = Theme.FontBody;
        ClientSize = new Size(Px(500), Px(330));

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            Padding = new Padding(Px(22), Px(16), Px(22), Px(16)),
            BackColor = Theme.PageBg
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Title
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Label Email
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Txt Email
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Label Pwd
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Txt Pwd
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Label Port
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Cbo Port
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Buttons

        var lblTitle = new Label
        {
            Text = "Tài khoản Gmail gửi vé (lưu tạm trong phiên)",
            Font = Theme.FontHeading,
            ForeColor = Theme.Accent,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(12))
        };

        var lblEmail = new Label
        {
            Text = "Gmail gửi *",
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(4))
        };

        _txtSender = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "your-email@gmail.com",
            Text = _config.SenderEmail,
            Font = Theme.FontBody,
            Margin = new Padding(0, 0, 0, Px(10))
        };

        var lblPwd = new Label
        {
            Text = "Gmail App Password (16 ký tự) *",
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(4))
        };

        _txtPassword = new TextBox
        {
            Dock = DockStyle.Top,
            UseSystemPasswordChar = true,
            PlaceholderText = "Dán mã App Password 16 ký tự",
            Text = _config.AppPassword,
            Font = Theme.FontBody,
            Margin = new Padding(0, 0, 0, Px(10))
        };

        var lblPort = new Label
        {
            Text = "Cổng SMTP (smtp.gmail.com)",
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, Px(4))
        };

        _cboPort = new ComboBox
        {
            Dock = DockStyle.Left,
            Width = Px(240),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Theme.FontBody,
            Margin = new Padding(0, 0, 0, Px(12))
        };
        _cboPort.Items.AddRange(new object[] { "465 (SSL/TLS)", "587 (STARTTLS)" });
        _cboPort.SelectedIndex = _config.Port == 587 ? 1 : 0;

        var btnBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(0, Px(8), 0, 0),
            BackColor = Color.Transparent
        };

        var btnSave = new Button
        {
            Text = "Lưu cấu hình",
            Size = new Size(Px(136), Px(36)),
            Margin = new Padding(Px(8), 0, 0, 0)
        };
        Theme.StylePrimaryButton(btnSave, 8);
        btnSave.Click += (_, _) =>
        {
            if (!EmailTicketService.IsValidEmail(_txtSender.Text))
            {
                MessageBox.Show("Email gửi không đúng định dạng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string cleanPwd = EmailTicketService.NormalizeAppPassword(_txtPassword.Text);
            if (string.IsNullOrWhiteSpace(cleanPwd))
            {
                MessageBox.Show("Vui lòng nhập Gmail App Password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _config.SenderEmail = _txtSender.Text.Trim();
            _config.AppPassword = cleanPwd;
            _config.Port = _cboPort.SelectedIndex == 1 ? 587 : 465;
            DialogResult = DialogResult.OK;
            Close();
        };

        var btnCancel = new Button
        {
            Text = "Hủy",
            Size = new Size(Px(84), Px(36)),
            Margin = new Padding(0)
        };
        Theme.StyleSecondaryButton(btnCancel, 8);
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        btnBar.Controls.Add(btnSave);
        btnBar.Controls.Add(btnCancel);

        root.Controls.Add(lblTitle, 0, 0);
        root.Controls.Add(lblEmail, 0, 1);
        root.Controls.Add(_txtSender, 0, 2);
        root.Controls.Add(lblPwd, 0, 3);
        root.Controls.Add(_txtPassword, 0, 4);
        root.Controls.Add(lblPort, 0, 5);
        root.Controls.Add(_cboPort, 0, 6);
        root.Controls.Add(btnBar, 0, 7);

        Controls.Add(root);
    }
}
