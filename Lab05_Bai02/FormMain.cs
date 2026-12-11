
using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MailKit.Search;

namespace Lab05_Bai02;

public partial class FormMain : Form
{
    private TextBox txtEmail = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Label lblTotal = null!;
    private Label lblRecent = null!;
    private ListView listViewEmails = null!;

    private ImapClient? _imapClient;

    private const int MaxEmailsToDisplay = 30;

    public FormMain()
    {
        InitializeComponent();

        BuildUI();

        FormClosed += (_, _) =>
        {
            _imapClient?.Dispose();
            _imapClient = null;
        };
    }

    // ==========================================
    // 1. BUILD USER INTERFACE
    // ==========================================

    private void BuildUI()
    {
        Text = "Lab 5 - Email Client";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 680);
        MinimumSize = new Size(850, 550);

        BackColor = Color.FromArgb(245, 247, 251);
        Font = new Font("Segoe UI", 10F);

        var mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(22),
            BackColor = BackColor
        };

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 65));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 105));

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100));

        Controls.Add(mainLayout);

        // HEADER

        var titlePanel = new Panel
        {
            Dock = DockStyle.Fill
        };

        var lblTitle = new Label
        {
            Text = "Email Inbox",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 48, 70),
            Location = new Point(0, 0),
            Size = new Size(400, 38)
        };

        var lblSubtitle = new Label
        {
            Text = "Quản lý và đọc email thông qua IMAP",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Gray,
            Location = new Point(2, 39),
            Size = new Size(400, 23)
        };

        titlePanel.Controls.Add(lblTitle);
        titlePanel.Controls.Add(lblSubtitle);

        mainLayout.Controls.Add(titlePanel, 0, 0);

        // LOGIN PANEL

        var loginPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12),
            Margin = new Padding(0, 8, 0, 12)
        };

        var loginLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1
        };

        float[] columnWidths = { 9, 32, 12, 27, 20 };

        foreach (float width in columnWidths)
        {
            loginLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, width));
        }

        var lblEmail = new Label
        {
            Text = "Email:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };

        txtEmail = new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 20, 8, 20),
            PlaceholderText = "Nhập email..."
        };

        var lblPassword = new Label
        {
            Text = "Password:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };

        txtPassword = new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 20, 8, 20),
            UseSystemPasswordChar = true,
            PlaceholderText = "App Password..."
        };

        btnLogin = new Button
        {
            Text = "LOGIN",
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 17, 8, 17),
            BackColor = Color.FromArgb(45, 105, 190),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += BtnLogin_Click;

        loginLayout.Controls.Add(lblEmail, 0, 0);
        loginLayout.Controls.Add(txtEmail, 1, 0);
        loginLayout.Controls.Add(lblPassword, 2, 0);
        loginLayout.Controls.Add(txtPassword, 3, 0);
        loginLayout.Controls.Add(btnLogin, 4, 0);

        loginPanel.Controls.Add(loginLayout);

        mainLayout.Controls.Add(loginPanel, 0, 1);

        // EMAIL LIST PANEL

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(15)
        };

        var listHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 48
        };

        var lblListTitle = new Label
        {
            Text = "Danh sách email",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 48, 70),
            Dock = DockStyle.Left,
            Width = 250,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var statsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };

        lblTotal = new Label
        {
            Text = "Total: 0",
            AutoSize = true,
            Margin = new Padding(12, 13, 12, 8)
        };

        lblRecent = new Label
        {
            Text = "Recent: N/A",
            AutoSize = true,
            Margin = new Padding(12, 13, 12, 8)
        };

        statsPanel.Controls.Add(lblTotal);
        statsPanel.Controls.Add(lblRecent);

        listHeader.Controls.Add(statsPanel);
        listHeader.Controls.Add(lblListTitle);

        listViewEmails = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            HideSelection = false,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9.5F)
        };

        listViewEmails.Columns.Add("Subject", 450);
        listViewEmails.Columns.Add("From", 250);
        listViewEmails.Columns.Add("Date", 200);

        listViewEmails.SizeChanged += (_, _) =>
        {
            int width = listViewEmails.ClientSize.Width;

            if (width > 0)
            {
                listViewEmails.Columns[0].Width =
                    (int)(width * 0.48);

                listViewEmails.Columns[1].Width =
                    (int)(width * 0.27);

                listViewEmails.Columns[2].Width =
                    (int)(width * 0.25);
            }
        };

        contentPanel.Controls.Add(listViewEmails);
        contentPanel.Controls.Add(listHeader);

        mainLayout.Controls.Add(contentPanel, 0, 2);
    }

    // ==========================================
    // 2. LOGIN: CONNECT + AUTHENTICATE
    // ==========================================

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(
                "Vui lòng nhập Email và App Password.",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "CONNECTING...";

        listViewEmails.Items.Clear();

        ImapClient? client = new ImapClient();

        try
        {
            using var timeout =
                new CancellationTokenSource(
                    TimeSpan.FromSeconds(60));

            // STEP 1: CONNECT

            await client.ConnectAsync(
                "imap.gmail.com",
                993,
                SecureSocketOptions.SslOnConnect,
                timeout.Token
            );

            // STEP 2: AUTHENTICATE

            await client.AuthenticateAsync(
                email,
                password,
                timeout.Token
            );

            // STEP 3: GET INBOX

            var inbox = client.Inbox;

            // STEP 4: GET RECENT STATUS
            // Phải lấy status trước khi mở folder.

            string recentValue = "N/A";

            try
            {
                await inbox.StatusAsync(
                    StatusItems.Recent,
                    timeout.Token
                );

                recentValue = inbox.Recent.ToString();
            }
            catch (NotSupportedException)
            {
                // Server không hỗ trợ STATUS Recent.
            }
            catch (MailKit.CommandException)
            {
                // Server từ chối lệnh STATUS Recent.
            }
            catch (MailKit.ProtocolException)
            {
                // Server không trả response phù hợp.
            }

            // STEP 5: OPEN INBOX READ ONLY

            await inbox.OpenAsync(
                FolderAccess.ReadOnly,
                timeout.Token
            );

            // STEP 6: GET TOTAL EMAILS

            int total = inbox.Count;

            lblTotal.Text = $"Total: {total}";
            lblRecent.Text = $"Recent: {recentValue}";

            // STEP 7: SEARCH EMAIL UID

            var allUids = await inbox.SearchAsync(
                SearchQuery.All,
                timeout.Token
            );

            // Chỉ lấy 30 email mới nhất.

            var selectedUids = allUids
                .OrderBy(uid => uid.Id)
                .TakeLast(MaxEmailsToDisplay)
                .ToList();

            // STEP 8: FETCH EMAIL SUMMARIES

            if (selectedUids.Count > 0)
            {
                var summaries = await inbox.FetchAsync(
                    selectedUids,
                    MessageSummaryItems.Envelope |
                    MessageSummaryItems.InternalDate,
                    timeout.Token
                );

                // Sắp xếp email mới nhất lên trên.

                var orderedSummaries = summaries
                    .OrderByDescending(
                        message =>
                            message.InternalDate ??
                            message.Envelope?.Date
                    );

                // STEP 9: DISPLAY EMAILS

                foreach (var summary in orderedSummaries)
                {
                    string subject =
                        summary.Envelope?.Subject
                        ?? "(Không có tiêu đề)";

                    string from =
                        summary.Envelope?.From?.ToString()
                        ?? "(Không rõ người gửi)";

                    DateTimeOffset? receivedDate =
                        summary.Envelope?.Date ??
                        summary.InternalDate;

                    string date =
                        receivedDate.HasValue
                        ? receivedDate.Value
                            .ToLocalTime()
                            .ToString("dd/MM/yyyy HH:mm")
                        : "";

                    var item = new ListViewItem(subject);

                    item.SubItems.Add(from);
                    item.SubItems.Add(date);

                    listViewEmails.Items.Add(item);
                }
            }

            // KEEP CONNECTION

            ImapClient? oldClient = _imapClient;

            _imapClient = client;
            client = null;

            oldClient?.Dispose();

            // Remove password from textbox.

            txtPassword.Clear();

            MessageBox.Show(
                $"Đăng nhập thành công!\n\n" +
                $"Tổng số email: {total}\n" +
                $"Số email hiển thị: {selectedUids.Count}",
                "IMAP Login Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (MailKit.Security.AuthenticationException)
        {
            MessageBox.Show(
                "Xác thực thất bại.\n" +
                "Vui lòng kiểm tra Email và App Password.",
                "Authentication Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show(
                "Thao tác vượt quá thời gian chờ 60 giây.",
                "Timeout",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể hoàn thành thao tác IMAP.\n\n" +
                "Chi tiết: " + ex.Message,
                "IMAP Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
        finally
        {
            client?.Dispose();

            btnLogin.Enabled = true;

            btnLogin.Text =
                _imapClient?.IsAuthenticated == true
                ? "CONNECTED"
                : "LOGIN";
        }
    }
}
