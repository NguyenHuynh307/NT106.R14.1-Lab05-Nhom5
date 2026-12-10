using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Lab05_Bai05.Services;

public class RegisterPayload
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime Birthday { get; set; }
    public string Language { get; set; } = "Tiếng Việt";
    public string Sex { get; set; } = "Nam";
}

public class LoginPayload
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime Birthday { get; set; }
    public string Language { get; set; } = "Tiếng Việt";
    public string Sex { get; set; } = "Nam";
}

public class CreateFoodPayload
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
}

public class FoodDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string CreatedByUsername { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ContributorCount { get; set; } = 1;
    public List<string> Contributors { get; set; } = [];
}

public class PagedFoodsDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public List<FoodDto> Items { get; set; } = [];
}

public class LoginResultDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public UserDto User { get; set; } = new();
}

public class ApiErrorDto
{
    public string Message { get; set; } = string.Empty;
}

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public static class SessionContext
{
    public static string? AccessToken { get; set; }
    public static UserDto? CurrentUser { get; set; }

    public static void Clear()
    {
        AccessToken = null;
        CurrentUser = null;
    }
}

public sealed class FoodApiClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;

    public FoodApiClient(string baseUrl = "http://localhost:5287", int timeoutSeconds = 15)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(timeoutSeconds)
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterPayload payload, CancellationToken ct = default)
    {
        return await SendJsonAsync<RegisterPayload, UserDto>(
            HttpMethod.Post, "api/v1/auth/register", payload, requiresAuth: false, ct);
    }

    public async Task<LoginResultDto> LoginAsync(LoginPayload payload, CancellationToken ct = default)
    {
        LoginResultDto result = await SendJsonAsync<LoginPayload, LoginResultDto>(
            HttpMethod.Post, "api/v1/auth/login", payload, requiresAuth: false, ct);

        SessionContext.AccessToken = result.AccessToken;
        SessionContext.CurrentUser = result.User;
        return result;
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        UserDto user = await SendJsonAsync<object, UserDto>(
            HttpMethod.Get, "api/v1/user/me", body: null, requiresAuth: true, ct);

        SessionContext.CurrentUser = user;
        return user;
    }

    public async Task<PagedFoodsDto> GetFoodsAsync(
        int page = 1,
        int pageSize = 5,
        bool mine = false,
        CancellationToken ct = default)
    {
        string url = $"api/v1/foods?page={page}&pageSize={pageSize}&mine={mine.ToString().ToLowerInvariant()}";
        return await SendJsonAsync<object, PagedFoodsDto>(
            HttpMethod.Get, url, body: null, requiresAuth: mine, ct);
    }

    public async Task<FoodDto> CreateFoodAsync(CreateFoodPayload payload, CancellationToken ct = default)
    {
        return await SendJsonAsync<CreateFoodPayload, FoodDto>(
            HttpMethod.Post, "api/v1/foods", payload, requiresAuth: true, ct);
    }

    public async Task DeleteFoodAsync(string id, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ApiException(400, "Thiếu mã món ăn cần xóa.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/v1/foods/{Uri.EscapeDataString(id)}");
        if (!string.IsNullOrWhiteSpace(SessionContext.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionContext.AccessToken);
        }

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, ct);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new ApiException(408, "Yêu cầu tới máy chủ API bị quá thời gian chờ (timeout).");
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException(503, $"Không thể kết nối tới máy chủ API ({_http.BaseAddress}): {ex.Message}");
        }

        using (response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            string content = await response.Content.ReadAsStringAsync(ct);
            string message = $"Lỗi máy chủ ({(int)response.StatusCode}).";
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    var err = JsonSerializer.Deserialize<ApiErrorDto>(content, JsonOptions);
                    if (!string.IsNullOrWhiteSpace(err?.Message))
                    {
                        message = err.Message;
                    }
                }
                catch
                {
                    message = content;
                }
            }

            throw new ApiException((int)response.StatusCode, message);
        }
    }

    public async Task<FoodDto> GetRandomFoodAsync(bool mine = false, CancellationToken ct = default)
    {
        string url = $"api/v1/foods/random?mine={mine.ToString().ToLowerInvariant()}";
        return await SendJsonAsync<object, FoodDto>(
            HttpMethod.Get, url, body: null, requiresAuth: mine, ct);
    }

    private async Task<TResponse> SendJsonAsync<TRequest, TResponse>(
        HttpMethod method,
        string relativeUrl,
        TRequest? body,
        bool requiresAuth,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, relativeUrl);

        if (!string.IsNullOrWhiteSpace(SessionContext.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionContext.AccessToken);
        }
        else if (requiresAuth)
        {
            throw new ApiException(401, "Vui lòng đăng nhập để thực hiện thao tác này.");
        }

        if (body is not null)
        {
            string json = JsonSerializer.Serialize(body);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, ct);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new ApiException(408, "Yêu cầu tới máy chủ API bị quá thời gian chờ (timeout).");
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException(503, $"Không thể kết nối tới máy chủ API ({_http.BaseAddress}): {ex.Message}");
        }

        using (response)
        {
            string content = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                string message = $"Lỗi máy chủ ({(int)response.StatusCode}).";
                if (!string.IsNullOrWhiteSpace(content))
                {
                    try
                    {
                        var err = JsonSerializer.Deserialize<ApiErrorDto>(content, JsonOptions);
                        if (!string.IsNullOrWhiteSpace(err?.Message))
                        {
                            message = err.Message;
                        }
                    }
                    catch
                    {
                        message = content;
                    }
                }

                throw new ApiException((int)response.StatusCode, message);
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ApiException((int)response.StatusCode, "Phản hồi JSON từ máy chủ rỗng.");
            }

            TResponse? parsed = JsonSerializer.Deserialize<TResponse>(content, JsonOptions);
            if (parsed is null)
            {
                throw new ApiException((int)response.StatusCode, "Phản hồi JSON từ máy chủ rỗng.");
            }

            return parsed;
        }
    }

    public void Dispose() => _http.Dispose();
}