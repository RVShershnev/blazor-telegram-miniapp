using System.Text.Json.Serialization;

namespace BlazorApp2.Models;

public class TelegramInitData
{
    [JsonPropertyName("query_id")]
    public string? QueryId { get; set; }

    [JsonPropertyName("user")]
    public TelegramUser? User { get; set; }

    [JsonPropertyName("auth_date")]
    public long AuthDate { get; set; }

    [JsonPropertyName("hash")]
    public string Hash { get; set; } = string.Empty;

    [JsonPropertyName("start_param")]
    public string? StartParam { get; set; }
}

