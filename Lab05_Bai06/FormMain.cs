
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Lab05_Bai06;

public partial class FormMain : Form
{
    // =========================================
    // 1. FIELDS
    // =========================================

    private TextBox txtEmail = null!;
    private TextBox txtPassword = null!;

    private TextBox txtImapHost = null!;
    private TextBox txtImapPort = null!;

    private TextBox txtSmtpHost = null!;
    private TextBox txtSmtpPort = null!;

    private Button btnLogin = null!;
    private Button btnLogout = null!;
    private Button btnRefresh = null!;
    private Button btnCompose = null!;
    private Button btnReply = null!;

    private Label lblStatus = null!;
    private Label lblMessageInfo = null!;

    private ListView listViewEmails = null!;
    private RichTextBox txtMessageBody = null!;

    private ImapClient? _imapClient;
    private string _email = "";
    private string _password = "";

    private MimeMessage? _selectedMessage;
    private bool _loadingList = false;

    private const int MaxEmails = 100;

    // =========================================
    // 2. CONSTRUCTOR
    // =========================================

    public FormMain()
    {
        InitializeComponent();
        BuildUI();

        UpdateButtonState();

        FormClosed += (_, _) =>
        {
            _imapClient?.Dispose();
            _imapClient = null;

            // Không lưu mật khẩu xuống ổ đĩa.
            _password = "";
        };
    }

    // =========================================
    // 3. BUILD USER INTERFACE
    // =========================================

    private void BuildUI()
    {
        Text = "Lab 5 - Email Client";
        BackColor = Color.FromArgb(245, 247, 251);
        Font = new Font("Segoe UI", 9.5F);

        // MAIN LAYOUT

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(15),
            BackColor = BackColor
        };

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 180));

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        Controls.Add(root);

        // TOP PANEL

        var topPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(10)
        };

        topPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 48));

        topPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 55));

        topPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(topPanel, 0, 0);

        // TITLE

        var lblTitle = new Label
        {
            Text = "EMAIL CLIENT",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 75, 125),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };

        topPanel.Controls.Add(lblTitle, 0, 0);

        // LOGIN INFORMATION

        var loginPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true
        };

        topPanel.Controls.Add(loginPanel, 0, 1);

        loginPanel.Controls.Add(CreateLabel("Email:"));

        txtEmail = CreateTextBox(230);
        txtEmail.PlaceholderText = "Email address";
        loginPanel.Controls.Add(txtEmail);

        loginPanel.Controls.Add(CreateLabel("Password:"));

        txtPassword = CreateTextBox(180);
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.PlaceholderText = "App Password";
        loginPanel.Controls.Add(txtPassword);

        btnLogin = CreateButton("Đăng nhập", Color.RoyalBlue);
        btnLogin.Click += BtnLogin_Click;
        loginPanel.Controls.Add(btnLogin);

        btnLogout = CreateButton("Đăng xuất", Color.Gray);
        btnLogout.Click += BtnLogout_Click;
        loginPanel.Controls.Add(btnLogout);

        // SERVER SETTINGS AND ACTIONS

        var settingsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true
        };

        topPanel.Controls.Add(settingsPanel, 0, 2);

        settingsPanel.Controls.Add(CreateLabel("IMAP:"));

        txtImapHost = CreateTextBox(155);
        txtImapHost.Text = "imap.gmail.com";
        settingsPanel.Controls.Add(txtImapHost);

        txtImapPort = CreateTextBox(55);
        txtImapPort.Text = "993";
        settingsPanel.Controls.Add(txtImapPort);

        settingsPanel.Controls.Add(CreateLabel("SMTP:"));

        txtSmtpHost = CreateTextBox(155);
        txtSmtpHost.Text = "smtp.gmail.com";
        settingsPanel.Controls.Add(txtSmtpHost);

        txtSmtpPort = CreateTextBox(55);
        txtSmtpPort.Text = "465";
        settingsPanel.Controls.Add(txtSmtpPort);

        btnRefresh = CreateButton("Refresh", Color.SeaGreen);
        btnRefresh.Click += BtnRefresh_Click;
        settingsPanel.Controls.Add(btnRefresh);

        btnCompose = CreateButton("New Mail", Color.SteelBlue);
        btnCompose.Click += BtnCompose_Click;
        settingsPanel.Controls.Add(btnCompose);

        btnReply = CreateButton("Reply", Color.DarkOrange);
        btnReply.Click += BtnReply_Click;
        settingsPanel.Controls.Add(btnReply);

        // CONTENT SPLIT CONTAINER

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 440,
            BackColor = BackColor,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 10, 0, 0)
        };

        root.Controls.Add(split, 0, 1);

        // LEFT: EMAIL LIST

        var leftPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(8),
            BackColor = Color.White
        };

        leftPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 40));

        leftPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        split.Panel1.Controls.Add(leftPanel);

        var lblInbox = new Label
        {
            Text = "HỘP THƯ ĐẾN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 75, 125),
            TextAlign = ContentAlignment.MiddleLeft
        };

        leftPanel.Controls.Add(lblInbox, 0, 0);

        listViewEmails = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            HideSelection = false
        };

        listViewEmails.Columns.Add("Subject", 180);
        listViewEmails.Columns.Add("From", 140);
        listViewEmails.Columns.Add("Date", 120);

        listViewEmails.SelectedIndexChanged +=
            EmailList_SelectedIndexChanged;

        leftPanel.Controls.Add(listViewEmails, 0, 1);

        // RIGHT: EMAIL CONTENT

        var rightPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(10),
            BackColor = Color.White
        };

        rightPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 35));

        rightPanel.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 105));

        rightPanel.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        split.Panel2.Controls.Add(rightPanel);

        var lblContent = new Label
        {
            Text = "NỘI DUNG EMAIL",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 75, 125),
            Dock = DockStyle.Fill
        };

        rightPanel.Controls.Add(lblContent, 0, 0);

        lblMessageInfo = new Label
        {
            Text = "Chọn một email để xem nội dung.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(50, 60, 80)
        };

        rightPanel.Controls.Add(lblMessageInfo, 0, 1);

        txtMessageBody = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10F),
            WordWrap = true
        };

        rightPanel.Controls.Add(txtMessageBody, 0, 2);

        // STATUS

        lblStatus = new Label
        {
            Text = "Chưa đăng nhập",
            Dock = DockStyle.Bottom,
            Height = 25,
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(lblStatus);
    }

    // =========================================
    // 4. UI HELPERS
    // =========================================

    private Label CreateLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(8, 10, 5, 5),
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private TextBox CreateTextBox(int width)
    {
        return new TextBox
        {
            Width = width,
            Height = 28,
            Margin = new Padding(5, 5, 8, 5)
        };
    }

    private Button CreateButton(string text, Color color)
    {
        return new Button
        {
            Text = text,
            Width = 95,
            Height = 32,
            Margin = new Padding(5, 4, 5, 4),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
    }

    private void UpdateButtonState()
    {
        bool loggedIn =
            _imapClient?.IsAuthenticated == true;

        btnLogin.Enabled = !loggedIn;
        btnLogout.Enabled = loggedIn;
        btnRefresh.Enabled = loggedIn;
        btnCompose.Enabled = loggedIn;
        btnReply.Enabled = loggedIn && _selectedMessage != null;
    }

    // =========================================
    // 5. LOGIN
    // =========================================

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        string imapHost = txtImapHost.Text.Trim();

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(
                "Vui lòng nhập Email và Password."
            );
            return;
        }

        if (!int.TryParse(txtImapPort.Text, out int imapPort) ||
            imapPort < 1 || imapPort > 65535 ||
            string.IsNullOrWhiteSpace(imapHost))
        {
            MessageBox.Show("Cấu hình IMAP không hợp lệ.");
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "Đang đăng nhập...";
        lblStatus.Text = "Đang kết nối IMAP...";

        ImapClient? candidate = new ImapClient
        {
            Timeout = 60000
        };

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(60)
                );

            // CONNECT

            await candidate.ConnectAsync(
                imapHost,
                imapPort,
                SecureSocketOptions.SslOnConnect,
                timeout.Token
            );

            // AUTHENTICATE

            await candidate.AuthenticateAsync(
                email,
                password,
                timeout.Token
            );

            // OPEN INBOX

            await candidate.Inbox.OpenAsync(
                FolderAccess.ReadOnly,
                timeout.Token
            );

            _imapClient?.Dispose();

            _imapClient = candidate;
            candidate = null;

            _email = email;
            _password = password;

            lblStatus.Text =
                $"Đã đăng nhập: {_email}";

            MessageBox.Show(
                "Đăng nhập thành công!",
                "Email Client",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            UpdateButtonState();

            await RefreshInboxAsync();
        }
        catch (MailKit.Security.AuthenticationException)
        {
            lblStatus.Text = "Xác thực thất bại.";

            MessageBox.Show(
                "Sai thông tin xác thực tài khoản.",
                "Authentication Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show("Kết nối bị Timeout.");
            lblStatus.Text = "Timeout.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "IMAP Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            lblStatus.Text = "Kết nối thất bại.";
        }
        finally
        {
            candidate?.Dispose();

            btnLogin.Text = "Đăng nhập";

            UpdateButtonState();
        }
    }

    // =========================================
    // 6. REFRESH EMAIL
    // =========================================

    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await RefreshInboxAsync();
    }

    private async Task RefreshInboxAsync()
    {
        if (_imapClient == null ||
            !_imapClient.IsAuthenticated)
        {
            return;
        }

        btnRefresh.Enabled = false;
        lblStatus.Text = "Đang tải email...";

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(60)
                );

            var inbox = _imapClient.Inbox;

            // Đóng folder cũ, mở lại để cập nhật danh sách.
            if (inbox.IsOpen)
            {
                await inbox.CloseAsync(
                    false,
                    timeout.Token
                );
            }

            await inbox.OpenAsync(
                FolderAccess.ReadOnly,
                timeout.Token
            );

            int total = inbox.Count;

            _loadingList = true;

            listViewEmails.Items.Clear();
            _selectedMessage = null;
            lblMessageInfo.Text = "Chọn email để đọc.";
            txtMessageBody.Clear();

            if (total > 0)
            {
                int start = Math.Max(0, total - MaxEmails);

                var summaries = await inbox.FetchAsync(
                    start,
                    total - 1,
                    MessageSummaryItems.UniqueId |
                    MessageSummaryItems.Envelope |
                    MessageSummaryItems.InternalDate,
                    timeout.Token
                );

                // Email mới nhất hiển thị trước.
                for (int i = summaries.Count - 1; i >= 0; i--)
                {
                    var summary = summaries[i];

                    string subject =
                        summary.Envelope?.Subject
                        ?? "(Không có tiêu đề)";

                    string from =
                        summary.Envelope?.From?.ToString()
                        ?? "Unknown";

                    DateTimeOffset? date =
                        summary.Envelope?.Date ??
                        summary.InternalDate;

                    string dateText = date.HasValue
                        ? date.Value.ToLocalTime()
                            .ToString("dd/MM/yyyy HH:mm")
                        : "";

                    var item = new ListViewItem(subject);

                    item.SubItems.Add(from);
                    item.SubItems.Add(dateText);

                    item.Tag = summary.UniqueId;

                    listViewEmails.Items.Add(item);
                }
            }

            _loadingList = false;

            lblStatus.Text =
                $"Total: {total} | Hiển thị: {listViewEmails.Items.Count}";
        }
        catch (OperationCanceledException)
        {
            _loadingList = false;
            MessageBox.Show("Tải email vượt quá thời gian chờ.");
        }
        catch (Exception ex)
        {
            _loadingList = false;

            MessageBox.Show(
                ex.Message,
                "Refresh Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            UpdateButtonState();
        }
    }

    // =========================================
    // 7. READ SELECTED EMAIL
    // =========================================

    private async void EmailList_SelectedIndexChanged(
        object? sender,
        EventArgs e)
    {
        if (_loadingList ||
            listViewEmails.SelectedItems.Count == 0 ||
            _imapClient == null)
        {
            return;
        }

        if (listViewEmails.SelectedItems[0].Tag is not UniqueId uid)
        {
            return;
        }

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(60)
                );

            lblStatus.Text = "Đang đọc email...";

            var message = await _imapClient.Inbox.GetMessageAsync(
                uid,
                timeout.Token
            );

            _selectedMessage = message;

            string from = message.From.ToString();
            string to = message.To.ToString();

            string subject =
                message.Subject ?? "(Không có tiêu đề)";

            string date =
                message.Date.ToLocalTime()
                    .ToString("dd/MM/yyyy HH:mm");

            lblMessageInfo.Text =
                $"From: {from}\n" +
                $"To: {to}\n" +
                $"Subject: {subject}\n" +
                $"Date: {date}";

            txtMessageBody.Text = GetReadableBody(message);

            lblStatus.Text = "Đọc email thành công.";

            UpdateButtonState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Read Email Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private string GetReadableBody(MimeMessage message)
    {
        if (!string.IsNullOrWhiteSpace(message.TextBody))
        {
            return message.TextBody;
        }

        if (!string.IsNullOrWhiteSpace(message.HtmlBody))
        {
            return ConvertHtmlToText(message.HtmlBody);
        }

        return "(Email không có nội dung văn bản.)";
    }

    private string ConvertHtmlToText(string html)
    {
        string result = Regex.Replace(
            html,
            @"<(br|/p|/div|/li|/tr)[^>]*>",
            Environment.NewLine,
            RegexOptions.IgnoreCase
        );

        result = Regex.Replace(
            result,
            @"<[^>]+>",
            " "
        );

        return WebUtility.HtmlDecode(result).Trim();
    }

    // =========================================
    // 8. LOGOUT
    // =========================================

    private async void BtnLogout_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_imapClient != null &&
                _imapClient.IsConnected)
            {
                using var timeout =
                    new CancellationTokenSource(
                        TimeSpan.FromSeconds(15)
                    );

                await _imapClient.DisconnectAsync(
                    true,
                    timeout.Token
                );
            }
        }
        catch
        {
            // Vẫn giải phóng client khi ngắt kết nối lỗi.
        }
        finally
        {
            _imapClient?.Dispose();
            _imapClient = null;

            _email = "";
            _password = "";

            txtPassword.Clear();

            listViewEmails.Items.Clear();

            txtMessageBody.Clear();

            lblMessageInfo.Text =
                "Chọn email để đọc.";

            lblStatus.Text = "Đã đăng xuất.";

            _selectedMessage = null;

            UpdateButtonState();
        }
    }

    // =========================================
    // 9. NEW EMAIL
    // =========================================

    private async void BtnCompose_Click(object? sender, EventArgs e)
    {
        if (!IsLoggedIn())
            return;

        using var form = new ComposeForm(
            "Soạn email mới"
        );

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await SendEmailAsync(form);
        }
    }

    // =========================================
    // 10. REPLY EMAIL
    // =========================================

    private async void BtnReply_Click(object? sender, EventArgs e)
    {
        if (!IsLoggedIn() || _selectedMessage == null)
        {
            MessageBox.Show("Vui lòng chọn email cần trả lời.");
            return;
        }

        var original = _selectedMessage;

        var replyAddresses =
            original.ReplyTo.Count > 0
            ? original.ReplyTo
            : original.From;

        string recipient = string.Join(
            "; ",
            replyAddresses.Mailboxes.Select(x => x.Address)
        );

        if (string.IsNullOrWhiteSpace(recipient))
        {
            MessageBox.Show(
                "Không tìm thấy địa chỉ người nhận để Reply."
            );
            return;
        }

        string subject = original.Subject ?? "";

        if (!subject.StartsWith(
            "Re:",
            StringComparison.OrdinalIgnoreCase))
        {
            subject = "Re: " + subject;
        }

        string quotedBody =
            "\n\n---------- Original Message ----------\n" +
            $"From: {original.From}\n" +
            $"Date: {original.Date}\n" +
            $"Subject: {original.Subject}\n\n" +
            GetReadableBody(original);

        using var form = new ComposeForm(
            "Reply Email",
            recipient,
            subject,
            quotedBody,
            original
        );

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await SendEmailAsync(form);
        }
    }

    // =========================================
    // 11. SEND EMAIL THROUGH SMTP
    // =========================================

    private async Task SendEmailAsync(ComposeForm form)
    {
        if (!IsLoggedIn())
            return;

        string smtpHost = txtSmtpHost.Text.Trim();

        if (string.IsNullOrWhiteSpace(smtpHost) ||
            !int.TryParse(txtSmtpPort.Text, out int smtpPort) ||
            smtpPort < 1 || smtpPort > 65535)
        {
            MessageBox.Show("Cấu hình SMTP không hợp lệ.");
            return;
        }

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(60)
                );

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(_email, _email)
            );

            string[] recipients = form.RecipientText
                .Split(
                    new[] { ';', ',' },
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );

            if (recipients.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập người nhận.");
                return;
            }

            foreach (string address in recipients)
            {
                message.To.Add(
                    MailboxAddress.Parse(address)
                );
            }

            message.Subject = form.SubjectText;

            // Giữ liên kết với email gốc khi Reply.
            if (form.OriginalMessage != null)
            {
                var original = form.OriginalMessage;

                if (!string.IsNullOrWhiteSpace(original.MessageId))
                {
                    message.InReplyTo = original.MessageId;
                    message.References.Add(original.MessageId);
                }

                foreach (string reference in original.References)
                {
                    if (!message.References.Contains(reference))
                    {
                        message.References.Add(reference);
                    }
                }
            }

            // BUILD MESSAGE BODY

            var builder = new BodyBuilder();

            if (form.IsHtml)
            {
                builder.HtmlBody = form.BodyText;
            }
            else
            {
                builder.TextBody = form.BodyText;
            }

            // ATTACH FILES

            foreach (string file in form.Attachments)
            {
                if (File.Exists(file))
                {
                    builder.Attachments.Add(file);
                }
            }

            message.Body = builder.ToMessageBody();

            // SMTP SECURITY
            // 465: SSL on connect
            // 587: STARTTLS

            SecureSocketOptions security =
                smtpPort == 465
                ? SecureSocketOptions.SslOnConnect
                : smtpPort == 587
                    ? SecureSocketOptions.StartTls
                    : SecureSocketOptions.Auto;

            using var smtp = new SmtpClient
            {
                Timeout = 60000
            };

            await smtp.ConnectAsync(
                smtpHost,
                smtpPort,
                security,
                timeout.Token
            );

            await smtp.AuthenticateAsync(
                _email,
                _password,
                timeout.Token
            );

            await smtp.SendAsync(
                message,
                timeout.Token
            );

            await smtp.DisconnectAsync(
                true,
                timeout.Token
            );

            MessageBox.Show(
                "Email đã được gửi thành công!",
                "SMTP Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể gửi email.\n\n" + ex.Message,
                "SMTP Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    // =========================================
    // 12. CHECK LOGIN
    // =========================================

    private bool IsLoggedIn()
    {
        if (_imapClient?.IsAuthenticated == true)
        {
            return true;
        }

        MessageBox.Show(
            "Vui lòng đăng nhập trước.",
            "Chưa đăng nhập",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );

        return false;
    }
}

// =================================================
// 13. COMPOSE EMAIL FORM
// =================================================

internal sealed class ComposeForm : Form
{
    private TextBox txtTo = null!;
    private TextBox txtSubject = null!;
    private TextBox txtBody = null!;

    private CheckBox chkHtml = null!;

    private ListBox lstAttachments = null!;

    private readonly System.Collections.Generic.List<string>
        _attachments = new();

    public string RecipientText => txtTo.Text;

    public string SubjectText => txtSubject.Text;

    public string BodyText => txtBody.Text;

    public bool IsHtml => chkHtml.Checked;

    public string[] Attachments => _attachments.ToArray();

    public MimeMessage? OriginalMessage { get; }

    public ComposeForm(
        string title,
        string to = "",
        string subject = "",
        string body = "",
        MimeMessage? originalMessage = null)
    {
        OriginalMessage = originalMessage;

        Text = title;
        Size = new Size(800, 650);
        MinimumSize = new Size(650, 500);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10F);

        BuildComposeUI(to, subject, body);
    }

    private void BuildComposeUI(
        string to,
        string subject,
        string body)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(15)
        };

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 45));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 35));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 115));

        layout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 50));

        Controls.Add(layout);

        // TO

        txtTo = new TextBox
        {
            Dock = DockStyle.Fill,
            Text = to,
            PlaceholderText = "Email người nhận (phân cách bằng ;)"
        };

        layout.Controls.Add(
            CreateRow("To:", txtTo), 0, 0);

        // SUBJECT

        txtSubject = new TextBox
        {
            Dock = DockStyle.Fill,
            Text = subject,
            PlaceholderText = "Subject"
        };

        layout.Controls.Add(
            CreateRow("Subject:", txtSubject), 0, 1);

        // HTML CHECKBOX

        chkHtml = new CheckBox
        {
            Text = "Gửi nội dung dưới dạng HTML",
            Dock = DockStyle.Fill
        };

        layout.Controls.Add(chkHtml, 0, 2);

        // BODY

        txtBody = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            AcceptsReturn = true,
            AcceptsTab = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = true,
            Text = body
        };

        layout.Controls.Add(txtBody, 0, 3);

        // ATTACHMENTS

        var attachmentPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };

        attachmentPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 75));

        attachmentPanel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 25));

        layout.Controls.Add(attachmentPanel, 0, 4);

        lstAttachments = new ListBox
        {
            Dock = DockStyle.Fill
        };

        attachmentPanel.Controls.Add(lstAttachments, 0, 0);

        var attachmentButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown
        };

        attachmentPanel.Controls.Add(
            attachmentButtons, 1, 0);

        var btnAdd = new Button
        {
            Text = "Browse File",
            Width = 130
        };

        btnAdd.Click += BtnAddAttachment_Click;

        var btnRemove = new Button
        {
            Text = "Remove File",
            Width = 130
        };

        btnRemove.Click += BtnRemoveAttachment_Click;

        attachmentButtons.Controls.Add(btnAdd);
        attachmentButtons.Controls.Add(btnRemove);

        // BOTTOM BUTTONS

        var bottomPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };

        layout.Controls.Add(bottomPanel, 0, 5);

        var btnSend = new Button
        {
            Text = "SEND",
            Width = 110,
            Height = 34,
            BackColor = Color.RoyalBlue,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        btnSend.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtTo.Text))
            {
                MessageBox.Show("Vui lòng nhập người nhận.");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        var btnCancel = new Button
        {
            Text = "CANCEL",
            Width = 110,
            Height = 34,
            DialogResult = DialogResult.Cancel
        };

        bottomPanel.Controls.Add(btnSend);
        bottomPanel.Controls.Add(btnCancel);

        AcceptButton = btnSend;
        CancelButton = btnCancel;
    }

    private Control CreateRow(
        string label,
        Control input)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 90));

        panel.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        panel.Controls.Add(input, 1, 0);

        return panel;
    }

    private void BtnAddAttachment_Click(
        object? sender,
        EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
            CheckFileExists = true
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        foreach (string file in dialog.FileNames)
        {
            if (!_attachments.Contains(file))
            {
                _attachments.Add(file);
                lstAttachments.Items.Add(file);
            }
        }
    }

    private void BtnRemoveAttachment_Click(
        object? sender,
        EventArgs e)
    {
        int index = lstAttachments.SelectedIndex;

        if (index < 0)
            return;

        _attachments.RemoveAt(index);
        lstAttachments.Items.RemoveAt(index);
    }
}
