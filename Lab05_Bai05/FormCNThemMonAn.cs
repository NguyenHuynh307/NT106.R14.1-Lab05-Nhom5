using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using Lab05_Bai05.Services;

namespace Lab05_Bai05
{
    public partial class FormCNThemMonAn : Form
    {
        private const string ApiBaseUrl = "http://localhost:5287";
        private const string ContributionSubject = "Đóng góp món ăn";

        public FoodDto? CreatedFood { get; private set; }

        public FormCNThemMonAn()
        {
            InitializeComponent();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SessionContext.AccessToken))
            {
                MessageBox.Show("Bạn cần đăng nhập trước khi thêm món ăn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtTenMon.Text.Trim();
            decimal price = numGia.Value;
            string address = txtDiaChi.Text.Trim();
            string description = txtMoTa.Text.Trim();
            string image = txtDuongDanAnh.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            if (price < 0)
            {
                MessageBox.Show("Giá món ăn phải lớn hơn hoặc bằng 0.", "Lỗi dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ quán.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }

            btnLuu.Enabled = false;
            try
            {
                using var api = new FoodApiClient(ApiBaseUrl);

                CreatedFood = await api.CreateFoodAsync(new CreateFoodPayload
                {
                    Name = name,
                    Price = price,
                    Address = address,
                    Description = description,
                    Image = image
                });

                MessageBox.Show($"Đã thêm món \"{CreatedFood.Name}\"!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ApiException ex)
            {
                MessageBox.Show(ex.Message, "Thêm món thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLuu.Enabled = true;
            }
        }

        private async void btnGuiEmail_Click(object sender, EventArgs e)
        {
            string foodName = txtTenMon.Text.Trim();
            string imageUrlOrPath = txtDuongDanAnh.Text.Trim();
            string addressInput = txtDiaChi.Text.Trim();
            string descriptionInput = txtMoTa.Text.Trim();
            string emailAccount = txtEmailNhan.Text.Trim();
            string appPassword = txtAppPassword.Text.Trim().Replace(" ", string.Empty);

            if (string.IsNullOrWhiteSpace(foodName))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn trước khi gửi email đóng góp.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(emailAccount) || string.IsNullOrWhiteSpace(appPassword))
            {
                MessageBox.Show("Vui lòng nhập Email và App Password để gửi đóng góp.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmailNhan.Focus();
                return;
            }

            SetEmailButtonsEnabled(false);
            try
            {
                bool sendAnonymously = chkGuiAnDanh.Checked;
                string displayName = !sendAnonymously && SessionContext.CurrentUser is not null
                    ? $"{SessionContext.CurrentUser.LastName} {SessionContext.CurrentUser.FirstName}".Trim()
                    : string.Empty;

                // Cấu trúc 4 phần: <Tên món>;<Ảnh>;<Địa chỉ>;<Mô tả>
                string bodyContent = $"{foodName};{imageUrlOrPath};{addressInput};{descriptionInput}";

                var mimeMessage = new MimeKit.MimeMessage();
                // GỬI ẨN DANH (không Display Name) khi tích chkGuiAnDanh hoặc displayName rỗng; GỬI CÓ NAME khi bỏ tích và có displayName
                mimeMessage.From.Add(string.IsNullOrWhiteSpace(displayName)
                    ? new MimeKit.MailboxAddress(string.Empty, emailAccount) // Gửi ẩn danh: Display Name rỗng
                    : new MimeKit.MailboxAddress(displayName, emailAccount)); // Gửi có Name: gắn Display Name của người dùng
                mimeMessage.To.Add(new MimeKit.MailboxAddress(string.Empty, emailAccount));
                mimeMessage.Subject = ContributionSubject;
                mimeMessage.Body = new MimeKit.TextPart("plain")
                {
                    Text = bodyContent
                };

                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
                smtpClient.CheckCertificateRevocation = false;
                await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(emailAccount, appPassword);
                await smtpClient.SendAsync(mimeMessage);
                await smtpClient.DisconnectAsync(true);

                MessageBox.Show("Đã gửi email đóng góp món ăn đúng cấu trúc.", "Gửi thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gửi email thất bại: {ex.Message}", "Lỗi gửi mail",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetEmailButtonsEnabled(true);
            }
        }

        private async void btnTaiEmail_Click(object sender, EventArgs e)
        {
            string emailAccount = txtEmailNhan.Text.Trim();
            string appPassword = txtAppPassword.Text.Trim().Replace(" ", string.Empty);

            if (string.IsNullOrWhiteSpace(emailAccount) || string.IsNullOrWhiteSpace(appPassword))
            {
                MessageBox.Show("Vui lòng nhập Email và App Password để tải đóng góp từ hộp thư.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmailNhan.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(SessionContext.AccessToken))
            {
                MessageBox.Show("Bạn cần đăng nhập để lưu món ăn tải từ email vào hệ thống.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetEmailButtonsEnabled(false);
            try
            {
                string fallbackAddress = txtDiaChi.Text.Trim();
                decimal priceInput = numGia.Value;
                int addedCount = await ImportContributionsFromImapAsync(
                    "imap.gmail.com", 993, emailAccount, appPassword, fallbackAddress, priceInput);

                MessageBox.Show($"Đã tải và lưu {addedCount} món ăn mới từ email.", "Đồng bộ hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (addedCount > 0)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tải đóng góp từ email thất bại: {ex.Message}", "Lỗi tải mail",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetEmailButtonsEnabled(true);
            }
        }

        private async Task<int> ImportContributionsFromImapAsync(
            string imapHost,
            int imapPort,
            string emailAccount,
            string appPassword,
            string fallbackAddress,
            decimal priceInput)
        {
            using var client = new ImapClient();
            client.CheckCertificateRevocation = false;

            try
            {
                await client.ConnectAsync(imapHost, imapPort, useSsl: true);
                await client.AuthenticateAsync(emailAccount, appPassword);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadWrite);

                var query = SearchQuery.NotSeen.And(SearchQuery.SubjectContains(ContributionSubject));
                var uids = await inbox.SearchAsync(query);

                using var api = new FoodApiClient(ApiBaseUrl);
                int addedCount = 0;

                foreach (var uid in uids)
                {
                    var message = await inbox.GetMessageAsync(uid);

                    var senderMailbox = message.From.Mailboxes.FirstOrDefault();
                    // XỬ LÝ TÊN NGƯỜI ĐÓNG GÓP KHI NHẬN MAIL:
                    // - Có Name: lấy tên hiển thị của người gửi
                    // - Không có Name (null/rỗng/khoảng trắng): gán "Người ẩn danh" (ẩn danh)
                    string contributorName = !string.IsNullOrWhiteSpace(senderMailbox?.Name)
                        ? senderMailbox.Name.Trim() // Gửi có Name: dùng Display Name từ header From
                        : "Người ẩn danh"; // Gửi ẩn danh: thiếu Display Name nên mặc định là "Người ẩn danh"

                    string body = !string.IsNullOrWhiteSpace(message.TextBody)
                        ? message.TextBody
                        : (message.HtmlBody ?? string.Empty);

                    string[] lines = body.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string rawLine in lines)
                    {
                        string trimmedLine = rawLine.Trim();
                        if (string.IsNullOrWhiteSpace(trimmedLine))
                        {
                            continue;
                        }

                        string[] parts = trimmedLine.Split(';', 4);
                        string foodName = parts[0].Trim();
                        string imagePath = parts.Length > 1 ? parts[1].Trim() : string.Empty;
                        string address = parts.Length > 2 && !string.IsNullOrWhiteSpace(parts[2])
                            ? parts[2].Trim()
                            : (!string.IsNullOrWhiteSpace(fallbackAddress)
                                ? fallbackAddress
                                : "Chưa cập nhật địa chỉ");
                        string userDescription = parts.Length > 3 ? parts[3].Trim() : string.Empty;

                        if (string.IsNullOrWhiteSpace(foodName))
                        {
                            continue;
                        }

                        string description = string.IsNullOrWhiteSpace(userDescription)
                            ? $"[EmailSender: {contributorName}]"
                            : $"{userDescription}\r\n[EmailSender: {contributorName}]";

                        try
                        {
                            CreatedFood = await api.CreateFoodAsync(new CreateFoodPayload
                            {
                                Name = foodName,
                                Price = priceInput,
                                Address = address,
                                Description = description,
                                Image = imagePath
                            });

                            addedCount++;
                        }
                        catch (ApiException ex) when (ex.StatusCode == 409)
                        {
                        }
                    }

                    await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);
                }

                return addedCount;
            }
            finally
            {
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(true);
                }
            }
        }

        private void SetEmailButtonsEnabled(bool enabled)
        {
            btnGuiEmail.Enabled = enabled;
            btnTaiEmail.Enabled = enabled;
            btnLuu.Enabled = enabled;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTenMon.Clear();
            numGia.Value = numGia.Minimum;
            txtDiaChi.Clear();
            txtMoTa.Clear();
            txtDuongDanAnh.Clear();
            if (picPreview.Image is not null)
            {
                var oldImage = picPreview.Image;
                picPreview.Image = null;
                oldImage.Dispose();
            }
            txtTenMon.Focus();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Chọn hình ảnh món ăn",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp|Tất cả tệp (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string selectedPath = dialog.FileName;
            txtDuongDanAnh.Text = selectedPath;

            if (picPreview.Image is not null)
            {
                var oldImage = picPreview.Image;
                picPreview.Image = null;
                oldImage.Dispose();
            }

            using var stream = new FileStream(selectedPath, FileMode.Open, FileAccess.Read);
            using var tempImage = Image.FromStream(stream);
            picPreview.Image = new Bitmap(tempImage);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}