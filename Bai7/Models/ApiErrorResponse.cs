using System.Text.Json.Serialization;

namespace Bai7.Models;

public sealed class ApiErrorResponse
{
    [JsonPropertyName("detail")]
    public string? Detail { get; set; }
}
