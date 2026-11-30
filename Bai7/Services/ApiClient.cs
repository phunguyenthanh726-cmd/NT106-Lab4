using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Bai7.Services;

public static class ApiClient
{
    public static readonly Uri BaseAddress = new("https://nt106.uitiot.vn/");

    private static readonly HttpClient HttpClient = CreateHttpClient();

    public static Task<string> GetAsync(
        string endpoint,
        string? accessToken = null,
        string? tokenType = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync(HttpMethod.Get, endpoint, null, accessToken, tokenType, cancellationToken);
    }

    public static Task<string> PostJsonAsync<T>(
        string endpoint,
        T body,
        string? accessToken = null,
        string? tokenType = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync(HttpMethod.Post, endpoint, JsonContent.Create(body), accessToken, tokenType, cancellationToken);
    }

    public static Task<string> PostMultipartAsync(
        string endpoint,
        IReadOnlyDictionary<string, string> formFields,
        string? accessToken = null,
        string? tokenType = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(formFields);

        var content = new MultipartFormDataContent();
        foreach (var field in formFields)
        {
            content.Add(new StringContent(field.Value), field.Key);
        }

        return SendAsync(HttpMethod.Post, endpoint, content, accessToken, tokenType, cancellationToken);
    }

    public static Task<string> DeleteAsync(
        string endpoint,
        string? accessToken = null,
        string? tokenType = null,
        CancellationToken cancellationToken = default)
    {
        return SendAsync(HttpMethod.Delete, endpoint, null, accessToken, tokenType, cancellationToken);
    }

    private static async Task<string> SendAsync(
        HttpMethod method,
        string endpoint,
        HttpContent? content,
        string? accessToken,
        string? tokenType,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, endpoint)
        {
            Content = content
        };

        AddAuthorizationHeader(request, accessToken, tokenType);

        HttpResponseMessage response;
        try
        {
            response = await HttpClient.SendAsync(request, cancellationToken);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException($"The API request timed out after {HttpClient.Timeout}.", exception);
        }

        using (response)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"API request failed with HTTP {(int)response.StatusCode} ({response.StatusCode}). Response: {responseBody}",
                    null,
                    response.StatusCode);
            }

            return responseBody;
        }
    }

    private static void AddAuthorizationHeader(
        HttpRequestMessage request,
        string? accessToken,
        string? tokenType)
    {
        if (accessToken is null && tokenType is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(tokenType))
        {
            throw new ArgumentException("Both the access token and token type are required for authorization.");
        }

        request.Headers.Authorization = new AuthenticationHeaderValue(tokenType, accessToken);
    }

    private static HttpClient CreateHttpClient()
    {
        return new HttpClient
        {
            BaseAddress = BaseAddress,
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
}
