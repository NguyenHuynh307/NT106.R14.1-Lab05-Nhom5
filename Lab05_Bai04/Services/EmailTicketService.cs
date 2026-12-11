using System.Drawing.Imaging;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;
using Lab05_Bai04.Models;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace Lab05_Bai04.Services;

public sealed class SmtpConfig
{
    public string SenderEmail { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 465;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(SenderEmail) &&
        !string.IsNullOrWhiteSpace(AppPassword);
}

public static class EmailTicketService
{
    private static readonly CultureInfo ViCulture = new("vi-VN");
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(12) };

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        string trimmed = email.Trim();
        if (!MailAddress.TryCreate(trimmed, out var addr)) return false;
        return string.Equals(addr.Address, trimmed, StringComparison.OrdinalIgnoreCase)
               && trimmed.Contains('.');
    }

    public static string NormalizeAppPassword(string raw)
        => new string(raw.Where(c => !char.IsWhiteSpace(c)).ToArray());

    public static async Task SendTicketEmailAsync(
        SmtpConfig config,
        BookingReceipt receipt,
        MovieInfo movie,
        string customerEmail,
        Image? cachedPoster = null)
    {
        if (!config.IsConfigured)
            throw new InvalidOperationException("Chưa cấu hình tài khoản SMTP (Email gửi & App Password).");

        if (!IsValidEmail(customerEmail))
            throw new ArgumentException("Địa chỉ Email khách hàng không hợp lệ.", nameof(customerEmail));

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Cineplex Nhóm 5 - NT106", config.SenderEmail.Trim()));
        message.To.Add(new MailboxAddress(receipt.CustomerName, customerEmail.Trim()));
        message.Subject = $"[Cineplex] Xác nhận đặt vé #{receipt.BookingId} — {receipt.MovieTitle}";

        var builder = new BodyBuilder();

        byte[]? posterBytes = await TryGetPosterBytesAsync(movie.PosterUrl, cachedPoster);
        string? posterCid = null;
        if (posterBytes is { Length: > 0 })
        {
            var imgPart = builder.LinkedResources.Add("poster.jpg", posterBytes, new ContentType("image", "jpeg"));
            imgPart.ContentId = MimeUtils.GenerateMessageId();
            posterCid = imgPart.ContentId;
        }

        builder.HtmlBody = BuildTicketHtml(receipt, movie, posterCid);
        builder.TextBody = BuildTicketPlainText(receipt);
        message.Body = builder.ToMessageBody();

        string cleanPassword = NormalizeAppPassword(config.AppPassword);

        using var client = new SmtpClient();
        var socketOpt = config.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(config.Host.Trim(), config.Port, socketOpt);
        await client.AuthenticateAsync(config.SenderEmail.Trim(), cleanPassword);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    private static async Task<byte[]?> TryGetPosterBytesAsync(string posterUrl, Image? cachedPoster)
    {
        if (!string.IsNullOrWhiteSpace(posterUrl))
        {
            try
            {
                return await Http.GetByteArrayAsync(posterUrl);
            }
            catch
            {
            }
        }

        if (cachedPoster is not null)
        {
            try
            {
                using var ms = new MemoryStream();
                using var bmp = new Bitmap(cachedPoster);
                bmp.Save(ms, ImageFormat.Jpeg);
                return ms.ToArray();
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static string BuildTicketHtml(BookingReceipt r, MovieInfo movie, string? posterCid)
    {
        string Enc(string s) => WebUtility.HtmlEncode(s);

        var seatRows = new StringBuilder();
        foreach (var s in r.Seats)
        {
            seatRows.Append($@"
                <tr>
                    <td style='padding:8px 10px;border-bottom:1px solid #ece6e8;font-weight:700;color:#7A1F3D;'>{Enc(s.SeatCode)}</td>
                    <td style='padding:8px 10px;border-bottom:1px solid #ece6e8;color:#333;'>{Enc(s.TierName)} (×{s.Multiplier:0.##})</td>
                    <td style='padding:8px 10px;border-bottom:1px solid #ece6e8;text-align:right;font-weight:600;color:#1F1F23;'>{s.Price.ToString("#,##0", ViCulture)} đ</td>
                </tr>");
        }

        string seatListText = string.Join(", ", r.Seats.Select(s => s.SeatCode));
        string posterBlock = posterCid is not null
            ? $@"<div style='text-align:center;background:#121214;padding:18px;'>
                    <img src='cid:{posterCid}' alt='Poster {Enc(r.MovieTitle)}' style='max-width:240px;width:100%;border-radius:10px;border:2px solid #7A1F3D;display:block;margin:0 auto;' />
                 </div>"
            : string.Empty;

        string genreInfo = string.IsNullOrWhiteSpace(movie.Genre) ? string.Empty : $"{Enc(movie.Genre)} • {Enc(movie.Duration)}";

        return $@"<!DOCTYPE html>
<html lang='vi'>
<head><meta charset='utf-8'></head>
<body style='margin:0;padding:20px;background-color:#F7F5F6;font-family:Segoe UI,Arial,sans-serif;color:#1F1F23;'>
  <div style='max-width:600px;margin:0 auto;background:#FFFFFF;border-radius:12px;overflow:hidden;border:1px solid #E6E2E4;'>
    <div style='background:#7A1F3D;padding:20px 24px;color:#FFFFFF;'>
      <div style='font-size:12px;letter-spacing:1.5px;text-transform:uppercase;opacity:0.88;'>CINEPLEX NHÓM 5 • VÉ ĐIỆN TỬ</div>
      <h1 style='margin:6px 0 2px 0;font-size:22px;line-height:1.3;'>{Enc(r.MovieTitle)}</h1>
      <div style='font-size:13px;opacity:0.9;'>{genreInfo}</div>
    </div>
    {posterBlock}
    <div style='padding:22px 24px;'>
      <p style='margin:0 0 14px 0;font-size:15px;'>Xin chào <strong>{Enc(r.CustomerName)}</strong>,</p>
      <p style='margin:0 0 16px 0;font-size:14px;color:#555;'>Đơn đặt vé của bạn đã được xác nhận thành công. Dưới đây là thông tin vé điện tử của bạn:</p>
      <table style='width:100%;border-collapse:collapse;background:#FAF7F8;border:1px solid #ECE4E6;border-radius:8px;margin-bottom:18px;'>
        <tr><td style='padding:8px 12px;color:#686870;width:36%;'>Mã đơn vé</td><td style='padding:8px 12px;font-weight:700;color:#7A1F3D;'>#{r.BookingId}</td></tr>
        <tr><td style='padding:8px 12px;color:#686870;'>Phòng chiếu</td><td style='padding:8px 12px;font-weight:600;'>Phòng {r.RoomNumber}</td></tr>
        <tr><td style='padding:8px 12px;color:#686870;'>Suất chiếu</td><td style='padding:8px 12px;font-weight:600;'>{Enc(r.ShowtimeText)}</td></tr>
        <tr><td style='padding:8px 12px;color:#686870;'>Ghế đã đặt ({r.Seats.Count} ghế)</td><td style='padding:8px 12px;font-weight:700;color:#7A1F3D;'>{Enc(seatListText)}</td></tr>
        <tr><td style='padding:8px 12px;color:#686870;'>Thời gian đặt</td><td style='padding:8px 12px;'>{r.CreatedAt:dd/MM/yyyy HH:mm:ss}</td></tr>
      </table>

      <table style='width:100%;border-collapse:collapse;margin-bottom:16px;font-size:14px;'>
        <thead>
          <tr style='background:#F6E9EC;color:#7A1F3D;'>
            <th style='padding:8px 10px;text-align:left;'>Ghế</th>
            <th style='padding:8px 10px;text-align:left;'>Loại vé</th>
            <th style='padding:8px 10px;text-align:right;'>Thành tiền</th>
          </tr>
        </thead>
        <tbody>
          {seatRows}
        </tbody>
        <tfoot>
          <tr>
            <td colspan='2' style='padding:12px 10px;font-weight:700;font-size:15px;'>TỔNG THANH TOÁN</td>
            <td style='padding:12px 10px;text-align:right;font-weight:700;font-size:17px;color:#7A1F3D;'>{r.TotalAmount.ToString("#,##0", ViCulture)} VNĐ</td>
          </tr>
        </tfoot>
      </table>

      <div style='background:#121214;color:#F5E6EB;padding:16px 18px;border-radius:8px;text-align:center;'>
        <div style='font-size:14px;font-weight:700;color:#FFFFFF;margin-bottom:4px;'>“Hẹn bạn ở rạp — Câu chuyện mới trên màn ảnh lớn!”</div>
        <div style='font-size:13px;color:#D8C9CE;'>Cảm ơn bạn đã đồng hành cùng Cineplex Nhóm 5. Chúc bạn có những phút giây xem phim thật trọn vẹn!</div>
      </div>
    </div>
  </div>
</body>
</html>";
    }

    private static string BuildTicketPlainText(BookingReceipt r)
    {
        var sb = new StringBuilder();
        sb.AppendLine("CINEPLEX NHOM 5 - XAC NHAN DAT VE THANH CONG");
        sb.AppendLine($"Ma don: #{r.BookingId}");
        sb.AppendLine($"Khach hang: {r.CustomerName}");
        sb.AppendLine($"Phim: {r.MovieTitle}");
        sb.AppendLine($"Phong: Phong {r.RoomNumber} | Suat chieu: {r.ShowtimeText}");
        sb.AppendLine($"Ghe da dat ({r.Seats.Count}): {string.Join(", ", r.Seats.Select(s => s.SeatCode))}");
        sb.AppendLine($"Tong thanh toan: {r.TotalAmount.ToString("#,##0", ViCulture)} VND");
        sb.AppendLine("Cam on ban da chon Cineplex Nhom 5 — Chuc ban xem phim vui ve!");
        return sb.ToString();
    }
}
