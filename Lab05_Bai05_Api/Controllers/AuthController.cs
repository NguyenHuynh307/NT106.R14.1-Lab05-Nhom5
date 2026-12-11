using Lab05_Bai05_Api.Models;
using Lab05_Bai05_Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Lab05_Bai05_Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private static readonly HashSet<string> ForbiddenUsernames = new(StringComparer.OrdinalIgnoreCase)
    {
        "admin", "administrator", "root", "support", "system", "moderator", "mod", "staff", "null", "undefined"
    };

    private static readonly Regex UsernameRegex = new(@"^[A-Za-z0-9._]+$", RegexOptions.Compiled);

    private static readonly Regex PhoneVnRegex = new(@"^0\d{9}$", RegexOptions.Compiled);

    private static readonly Regex NameRegex = new(@"^[\p{L}\s]+$", RegexOptions.Compiled);

    private readonly InMemoryDataStore _store;

    public AuthController(InMemoryDataStore store)
    {
        _store = store;
    }

    [HttpPost("register")]
    public ActionResult<UserResponse> Register([FromBody] RegisterRequest? req)
    {
        if (req is null)
        {
            return BadRequest(new ApiErrorResponse { Message = "Dữ liệu đăng ký không hợp lệ." });
        }

        string? validationError = ValidateRegisterRequest(req);
        if (validationError is not null)
        {
            return BadRequest(new ApiErrorResponse { Message = validationError });
        }

        if (_store.UsernameExists(req.Username))
        {
            return Conflict(new ApiErrorResponse { Message = "Tên đăng nhập đã tồn tại." });
        }

        UserAccount created = _store.AddUser(req);
        UserResponse response = InMemoryDataStore.ToUserResponse(created);

        return CreatedAtAction(nameof(GetCurrentUser), response);
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest? req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrEmpty(req.Password))
        {
            return BadRequest(new ApiErrorResponse { Message = "Vui lòng nhập tên đăng nhập và mật khẩu." });
        }

        var authResult = _store.Authenticate(req.Username, req.Password);
        if (authResult is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Tên đăng nhập hoặc mật khẩu không chính xác." });
        }

        return Ok(new LoginResponse
        {
            AccessToken = authResult.Value.Token,
            TokenType = "Bearer",
            User = InMemoryDataStore.ToUserResponse(authResult.Value.User)
        });
    }

    [HttpGet("/api/v1/user/me")]
    public ActionResult<UserResponse> GetCurrentUser()
    {
        UserAccount? user = ResolveCurrentUser();
        if (user is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Token không hợp lệ hoặc đã hết hạn." });
        }

        return Ok(InMemoryDataStore.ToUserResponse(user));
    }

    private UserAccount? ResolveCurrentUser()
    {
        string? authHeader = Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader))
        {
            return null;
        }

        const string bearerPrefix = "Bearer ";
        string token = authHeader.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase)
            ? authHeader[bearerPrefix.Length..].Trim()
            : authHeader.Trim();

        return _store.GetUserByToken(token);
    }

    private static string? ValidateRegisterRequest(RegisterRequest req)
    {
        string username = (req.Username ?? string.Empty).Trim();
        if (username.Length < 4 || username.Length > 30)
        {
            return "Tên đăng nhập phải dài từ 4 đến 30 ký tự.";
        }

        if (!UsernameRegex.IsMatch(username))
        {
            return "Tên đăng nhập chỉ gồm chữ cái không dấu, số, dấu gạch dưới (_) hoặc dấu chấm (.), không chứa khoảng trắng.";
        }

        if (ForbiddenUsernames.Contains(username))
        {
            return "Tên đăng nhập nằm trong danh sách từ cấm.";
        }

        string password = req.Password ?? string.Empty;
        if (password.Length < 8 || password.Length > 12)
        {
            return "Mật khẩu phải có độ dài từ 8 đến 12 ký tự.";
        }

        string email = (req.Email ?? string.Empty).Trim();
        if (!IsValidEmail(email))
        {
            return "Email không hợp lệ.";
        }

        string firstname = (req.FirstName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(firstname) || !NameRegex.IsMatch(firstname))
        {
            return "Tên không được để trống và không chứa số hoặc ký tự đặc biệt.";
        }

        string lastname = (req.LastName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(lastname) || !NameRegex.IsMatch(lastname))
        {
            return "Họ không được để trống và không chứa số hoặc ký tự đặc biệt.";
        }

        string phone = (req.Phone ?? string.Empty).Trim();
        if (!PhoneVnRegex.IsMatch(phone))
        {
            return "Số điện thoại Việt Nam phải gồm đúng 10 chữ số và bắt đầu bằng số 0.";
        }

        DateTime birthday = req.Birthday.Date;
        DateTime today = DateTime.Today;
        if (birthday > today)
        {
            return "Ngày sinh không được lớn hơn ngày hiện tại.";
        }

        int age = today.Year - birthday.Year;
        if (birthday > today.AddYears(-age))
        {
            age--;
        }

        if (age < 18)
        {
            return "Người dùng phải đủ từ 18 tuổi trở lên.";
        }

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Any(char.IsWhiteSpace))
        {
            return false;
        }

        try
        {
            var addr = new MailAddress(email);
            if (!string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string[] parts = email.Split('@');
            if (parts.Length != 2)
            {
                return false;
            }

            string domainPart = parts[1];
            if (string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(domainPart))
            {
                return false;
            }

            return domainPart.Contains('.') &&
                   !domainPart.Contains("..") &&
                   !domainPart.StartsWith('.') &&
                   !domainPart.EndsWith('.');
        }
        catch
        {
            return false;
        }
    }
}