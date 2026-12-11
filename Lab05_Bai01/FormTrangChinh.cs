using System.Net;
using System.Net.Mail;

namespace Lab05_Bai01
{
    public partial class FormTrangChinh : Form
    {
        public FormTrangChinh()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string from = txtFrom.Text.Trim();
            string to = txtTo.Text.Trim();
            string subject = txtSubject.Text;
            string body = txtBody.Text;

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ địa chỉ From và To.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thay bằng thông tin SMTP của mail server bạn sử dụng (ví dụ Gmail: smtp.gmail.com, port 587)
            const string smtpHost = "smtp.gmail.com";
            const int smtpPort = 587;
            const string username = "nqnm7002@gmail.com";
            const string appPassword = "gciwirzepxiuczhy";

            btnSend.Enabled = false;
            try
            {
                using var message = new MailMessage(from, to, subject, body);
                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, appPassword)
                };

                await client.SendMailAsync(message);

                MessageBox.Show("Gửi mail thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Địa chỉ email From hoặc To không đúng định dạng.", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SmtpException ex)
            {
                MessageBox.Show($"Lỗi gửi mail SMTP: {ex.Message}", "Lỗi SMTP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
    }
}
