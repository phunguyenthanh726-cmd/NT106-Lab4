using System.Net;
using System.Net.Http;
using System.Text.Json;
using Bai7.Models;

namespace Bai7.Services;

public static class AuthService
{
    private static TokenResponse? _session;

    public static bool IsAuthenticated => _session is not null;

    public static async Task<TokenResponse> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Vui lòng nhập tên đăng nhập.", nameof(username));
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Vui lòng nhập mật khẩu.", nameof(password));
        }

        _session = null;
        var responseJson = await ApiClient.PostMultipartAsync(
            "/auth/token",
            new Dictionary<string, string>
            {
                ["username"] = username,
                ["password"] = password
            },
            cancellationToken: cancellationToken);

        var token = JsonSerializer.Deserialize<TokenResponse>(responseJson);
        if (token is null || string.IsNullOrWhiteSpace(token.AccessToken) || string.IsNullOrWhiteSpace(token.TokenType))
        {
            throw new JsonException("Phản hồi đăng nhập không chứa access_token và token_type hợp lệ.");
        }

        _session = token;
        return token;
    }

    public static async Task<JsonElement> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var session = _session ?? throw new InvalidOperationException("Bạn chưa đăng nhập.");
        string responseJson;
        try
        {
            responseJson = await ApiClient.GetAsync(
                "/api/v1/user/me",
                session.AccessToken,
                session.TokenType,
                cancellationToken);
        }
        catch (HttpRequestException exception)
            when (exception.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            Logout();
            throw;
        }

        using var document = JsonDocument.Parse(responseJson);
        return document.RootElement.Clone();
    }

    public static void Logout()
    {
        _session = null;
    }

    public static string GetLoginErrorMessage(HttpRequestException exception)
    {
        if (exception.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            return "Tên đăng nhập hoặc mật khẩu không chính xác.";
        }

        const string responseMarker = " Response: ";
        var markerIndex = exception.Message.IndexOf(responseMarker, StringComparison.Ordinal);
        if (markerIndex >= 0)
        {
            var responseBody = exception.Message[(markerIndex + responseMarker.Length)..];
            try
            {
                var error = JsonSerializer.Deserialize<ApiErrorResponse>(responseBody);
                if (!string.IsNullOrWhiteSpace(error?.Detail))
                {
                    return error.Detail;
                }
            }
            catch (JsonException)
            {
                // The response body may not use the documented detail format.
            }
        }

        if (exception.StatusCode is HttpStatusCode.BadRequest)
        {
            return "Thông tin đăng nhập không được chấp nhận. Vui lòng kiểm tra lại.";
        }

        if (exception.StatusCode is not null)
        {
            return $"Máy chủ từ chối yêu cầu (HTTP {(int)exception.StatusCode}).";
        }

        return "Không thể kết nối đến máy chủ API. Vui lòng kiểm tra kết nối mạng.";
    }
}
