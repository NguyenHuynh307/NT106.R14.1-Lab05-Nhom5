using System.Drawing.Drawing2D;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;

namespace Lab05_Bai03;

public partial class FormMain : Form
{
    private sealed record MailRow(string Subject, string From, string DateText, string BodyPreview);

    private static readonly Color BgCream = Color.FromArgb(250, 246, 245);
    private static readonly Color CardWhite = Color.White;
    private static readonly Color CardBorder = Color.FromArgb(234, 224, 223);
    private static readonly Color InputBorder = Color.FromArgb(216, 203, 203);
    private static readonly Color PrimaryBurgundy = Color.FromArgb(122, 22, 49);
    private static readonly Color PrimaryHover = Color.FromArgb(148, 29, 61);
    private static readonly Color SoftBlush = Color.FromArgb(246, 233, 236);
    private static readonly Color BlushHover = Color.FromArgb(237, 215, 221);
    private static readonly Color RowAlt = Color.FromArgb(252, 249, 249);
    private static readonly Color TextDark = Color.FromArgb(31, 26, 28);
    private static readonly Color TextMuted = Color.FromArgb(111, 98, 102);

    private bool _showPassword;
    private bool _usePop3 = true;
    private int _mailLimit = 20;

    public FormMain()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ApplyCineplexPolish();
        UpdateProtocolButtons();
        UpdateLimitDisplay();
        AdjustColumns();
    }

    private void ApplyCineplexPolish()
    {
        BackColor = BgCream;

        StyleCard(pnlAuthCard, 14, CardBorder);
        StyleCard(pnlListCard, 14, CardBorder);
        StyleCard(pnlTotalStat, 12, Color.FromArgb(230, 205, 212));
        StyleCard(pnlRecentStat, 12, Color.FromArgb(230, 205, 212));

        // Ô nhập bo tròn kiểu Cineplex (viền đổi sang đỏ đô khi focus)
        StyleInputWrapper(pnlEmailWrap, txtEmail);
        StyleInputWrapper(pnlPwdWrap, txtPassword);
        StyleCard(pnlProtoWrap, 10, InputBorder);
        StyleCard(pnlLimitWrap, 10, InputBorder);

        // Nút bo tròn
        ApplyRoundedRegion(btnLogin, 10);
        btnLogin.Resize += (_, _) => ApplyRoundedRegion(btnLogin, 10);
        btnLogin.MouseEnter += (_, _) => btnLogin.BackColor = PrimaryHover;
        btnLogin.MouseLeave += (_, _) => btnLogin.BackColor = PrimaryBurgundy;

        ApplyRoundedRegion(btnTogglePwd, 7);
        btnTogglePwd.Resize += (_, _) => ApplyRoundedRegion(btnTogglePwd, 7);
        btnTogglePwd.MouseEnter += (_, _) => btnTogglePwd.BackColor = BlushHover;
        btnTogglePwd.MouseLeave += (_, _) => btnTogglePwd.BackColor = SoftBlush;

        ApplyRoundedRegion(btnPop3, 8);
        ApplyRoundedRegion(btnImap, 8);

        ApplyRoundedRegion(btnMinus, 14);
        ApplyRoundedRegion(btnPlus, 14);
        btnMinus.MouseEnter += (_, _) => btnMinus.BackColor = BlushHover;
        btnMinus.MouseLeave += (_, _) => btnMinus.BackColor = SoftBlush;
        btnPlus.MouseEnter += (_, _) => btnPlus.BackColor = BlushHover;
        btnPlus.MouseLeave += (_, _) => btnPlus.BackColor = SoftBlush;

        // ListView vẽ lại header & dòng, tự giãn kín 100% chiều ngang
        lvEmails.OwnerDraw = true;
        lvEmails.DrawColumnHeader += LvEmails_DrawColumnHeader;
        lvEmails.DrawItem += (_, e) => e.DrawDefault = false;
        lvEmails.DrawSubItem += LvEmails_DrawSubItem;
        lvEmails.Resize += (_, _) => AdjustColumns();
    }

    private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void ApplyRoundedRegion(Control ctrl, int radius)
    {
        if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
        using var path = CreateRoundedPath(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius);
        ctrl.Region = new Region(path);
    }

    private static void StyleCard(Panel panel, int radius, Color borderColor)
    {
        panel.Resize += (_, _) => panel.Invalidate();
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var path = CreateRoundedPath(rect, radius);
            using var brush = new SolidBrush(panel.BackColor);
            using var pen = new Pen(borderColor, 1f);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
        };
    }

    private static void StyleInputWrapper(Panel wrap, Control inner)
    {
        wrap.Tag = false;
        inner.Enter += (_, _) => { wrap.Tag = true; wrap.Invalidate(); };
        inner.Leave += (_, _) => { wrap.Tag = false; wrap.Invalidate(); };
        wrap.Click += (_, _) => inner.Focus();
        wrap.Resize += (_, _) => wrap.Invalidate();
        wrap.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool focused = wrap.Tag is true;
            var rect = new Rectangle(0, 0, wrap.Width - 1, wrap.Height - 1);
            using var path = CreateRoundedPath(rect, 10);
            using var bgBrush = new SolidBrush(CardWhite);
            using var pen = new Pen(focused ? PrimaryBurgundy : InputBorder, focused ? 1.8f : 1.1f);
            e.Graphics.FillPath(bgBrush, path);
            e.Graphics.DrawPath(pen, path);
        };
    }

    private void UpdateProtocolButtons()
    {
        btnPop3.BackColor = _usePop3 ? PrimaryBurgundy : Color.Transparent;
        btnPop3.ForeColor = _usePop3 ? Color.White : TextMuted;
        btnImap.BackColor = !_usePop3 ? PrimaryBurgundy : Color.Transparent;
        btnImap.ForeColor = !_usePop3 ? Color.White : TextMuted;
    }

    private void UpdateLimitDisplay()
    {
        lblLimitVal.Text = _mailLimit.ToString();
    }

    private void btnPop3_Click(object? sender, EventArgs e)
    {
        _usePop3 = true;
        UpdateProtocolButtons();
    }

    private void btnImap_Click(object? sender, EventArgs e)
    {
        _usePop3 = false;
        UpdateProtocolButtons();
    }

    private void btnMinus_Click(object? sender, EventArgs e)
    {
        if (_mailLimit > 5) _mailLimit -= 5;
        else if (_mailLimit > 1) _mailLimit -= 1;
        UpdateLimitDisplay();
    }

    private void btnPlus_Click(object? sender, EventArgs e)
    {
        if (_mailLimit < 100) _mailLimit = Math.Min(100, _mailLimit + 5);
        UpdateLimitDisplay();
    }

    private void AdjustColumns()
    {
        int avail = lvEmails.ClientSize.Width - 4;
        if (avail <= 240) return;

        int wDate = Math.Max(165, (int)(avail * 0.18));
        int wFrom = Math.Max(260, (int)(avail * 0.34));
        int wSubj = Math.Max(260, avail - wFrom - wDate);

        colSubject.Width = wSubj;
        colFrom.Width = wFrom;
        colDate.Width = wDate;
    }

    private void LvEmails_DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        using var bgBrush = new SolidBrush(SoftBlush);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        using var borderPen = new Pen(CardBorder);
        e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        e.Graphics.DrawLine(borderPen, e.Bounds.Right - 1, e.Bounds.Top + 4, e.Bounds.Right - 1, e.Bounds.Bottom - 4);

        var textRect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
        using var headerFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        TextRenderer.DrawText(
            e.Graphics,
            e.Header?.Text ?? string.Empty,
            headerFont,
            textRect,
            PrimaryBurgundy,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    private void LvEmails_DrawSubItem(object? sender, DrawListViewSubItemEventArgs e)
    {
        if (e.Item is null || e.SubItem is null) return;

        bool selected = e.Item.Selected;
        Color back = selected ? SoftBlush : (e.ItemIndex % 2 == 1 ? RowAlt : CardWhite);
        Color fore = selected ? PrimaryBurgundy : (e.ColumnIndex == 0 ? TextDark : TextMuted);

        using var bgBrush = new SolidBrush(back);
        e.Graphics.FillRectangle(bgBrush, e.Bounds);

        using var linePen = new Pen(Color.FromArgb(242, 235, 234));
        e.Graphics.DrawLine(linePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);

        var textRect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
        using var font = e.ColumnIndex == 0
            ? new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular)
            : new Font("Segoe UI", 9F, FontStyle.Regular);

        TextRenderer.DrawText(
            e.Graphics,
            e.SubItem.Text,
            font,
            textRect,
            fore,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    private void btnTogglePwd_Click(object? sender, EventArgs e)
    {
        _showPassword = !_showPassword;
        txtPassword.UseSystemPasswordChar = !_showPassword;
        btnTogglePwd.Text = _showPassword ? "Ẩn" : "Hiện";
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = new string(txtPassword.Text.Where(c => !char.IsWhiteSpace(c)).ToArray());

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(
                "Vui lòng nhập đầy đủ Email và App Password.",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        bool usePop3 = _usePop3;
        int limit = _mailLimit;

        SetLoadingState(true, usePop3
            ? "Đang kết nối POP3 (pop.gmail.com:995 SSL)..."
            : "Đang kết nối IMAP (imap.gmail.com:993 SSL)...");

        lvEmails.Items.Clear();
        lblTotalValue.Text = "0";
        lblRecentValue.Text = "0";

        try
        {
            var (total, recent, rows) = usePop3
                ? await FetchViaPop3Async(email, password, limit)
                : await FetchViaImapAsync(email, password, limit);

            lblTotalValue.Text = total.ToString();
            lblRecentValue.Text = recent.ToString();

            lvEmails.BeginUpdate();
            try
            {
                foreach (var row in rows)
                {
                    var item = new ListViewItem(row.Subject);
                    item.SubItems.Add(row.From);
                    item.SubItems.Add(row.DateText);
                    item.Tag = row;
                    lvEmails.Items.Add(item);
                }
            }
            finally
            {
                lvEmails.EndUpdate();
            }

            AdjustColumns();
            string protoName = usePop3 ? "POP3" : "IMAP";
            lblStatus.ForeColor = Color.FromArgb(27, 122, 67);
            lblStatus.Text = $"[{protoName}] Kết nối thành công — Hiển thị {rows.Count}/{total} thư mới nhất. (Nháy đúp vào thư để đọc nội dung)";
        }
        catch (AuthenticationException ex)
        {
            lblStatus.ForeColor = PrimaryBurgundy;
            lblStatus.Text = $"Đăng nhập thất bại: {ex.Message}";
            MessageBox.Show(
                $"Xác thực thất bại: {ex.Message}\n\nVui lòng kiểm tra lại Email, mã App Password 16 ký tự và cài đặt POP trong Gmail.",
                "Lỗi xác thực",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = PrimaryBurgundy;
            lblStatus.Text = $"Lỗi kết nối: {ex.Message}";
            MessageBox.Show(
                $"Không thể tải thư:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetLoadingState(false);
        }
    }

    private static async Task<(int Total, int Recent, List<MailRow> Rows)> FetchViaPop3Async(
        string email, string password, int limit)
    {
        var rows = new List<MailRow>();
        using var client = new Pop3Client();
        await client.ConnectAsync("pop.gmail.com", 995, SecureSocketOptions.SslOnConnect);
        await client.AuthenticateAsync(email, password);

        int total = client.Count;
        int take = Math.Min(limit, total);

        for (int i = total - 1; i >= total - take; i--)
        {
            MimeMessage msg = await client.GetMessageAsync(i);
            rows.Add(ToMailRow(msg));
        }

        await client.DisconnectAsync(true);
        return (total, rows.Count, rows);
    }

    private static async Task<(int Total, int Recent, List<MailRow> Rows)> FetchViaImapAsync(
        string email, string password, int limit)
    {
        var rows = new List<MailRow>();
        using var client = new ImapClient();
        await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
        await client.AuthenticateAsync(email, password);

        IMailFolder inbox = client.Inbox;
        await inbox.OpenAsync(FolderAccess.ReadOnly);

        int total = inbox.Count;
        int recent = inbox.Recent;
        int take = Math.Min(limit, total);

        for (int i = total - 1; i >= total - take; i--)
        {
            MimeMessage msg = await inbox.GetMessageAsync(i);
            rows.Add(ToMailRow(msg));
        }

        await client.DisconnectAsync(true);
        return (total, recent, rows);
    }

    private static MailRow ToMailRow(MimeMessage msg)
    {
        string subject = string.IsNullOrWhiteSpace(msg.Subject) ? "(Không có tiêu đề)" : msg.Subject.Trim();
        string from = msg.From.Count > 0 ? msg.From.ToString() : "(Không rõ người gửi)";
        string dateText = msg.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
        string body = !string.IsNullOrWhiteSpace(msg.TextBody)
            ? msg.TextBody
            : (string.IsNullOrWhiteSpace(msg.HtmlBody) ? "(Không có nội dung văn bản)" : msg.HtmlBody);

        return new MailRow(subject, from, dateText, body);
    }

    private void SetLoadingState(bool isLoading, string? statusText = null)
    {
        btnLogin.Enabled = !isLoading;
        btnLogin.Text = isLoading ? "Đang tải..." : "Đăng nhập  →";
        txtEmail.Enabled = !isLoading;
        txtPassword.Enabled = !isLoading;
        btnTogglePwd.Enabled = !isLoading;
        btnPop3.Enabled = !isLoading;
        btnImap.Enabled = !isLoading;
        btnMinus.Enabled = !isLoading;
        btnPlus.Enabled = !isLoading;
        Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;

        if (statusText is not null)
        {
            lblStatus.ForeColor = TextMuted;
            lblStatus.Text = statusText;
        }
    }

    private void lvEmails_DoubleClick(object? sender, EventArgs e)
    {
        if (lvEmails.SelectedItems.Count == 0) return;
        if (lvEmails.SelectedItems[0].Tag is not MailRow row) return;

        using var detailForm = new Form
        {
            Text = row.Subject,
            Size = new Size(760, 540),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = BgCream
        };

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 104,
            BackColor = PrimaryBurgundy,
            Padding = new Padding(18, 14, 18, 12)
        };

        var lblSub = new Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Text = row.Subject,
            AutoEllipsis = true
        };

        var lblMeta = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(245, 224, 230),
            Text = $"Từ: {row.From}{Environment.NewLine}Thời gian: {row.DateText}"
        };

        headerPanel.Controls.Add(lblMeta);
        headerPanel.Controls.Add(lblSub);

        var bodyHost = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            BackColor = BgCream
        };

        var txtDetail = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = CardWhite,
            ForeColor = TextDark,
            ScrollBars = ScrollBars.Both,
            Font = new Font("Segoe UI", 10F),
            Text = row.BodyPreview
        };

        bodyHost.Controls.Add(txtDetail);
        detailForm.Controls.Add(bodyHost);
        detailForm.Controls.Add(headerPanel);
        detailForm.ShowDialog(this);
    }
}
