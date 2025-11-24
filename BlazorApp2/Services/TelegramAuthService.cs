using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BlazorApp2.Models;

namespace BlazorApp2.Services;

public class TelegramAuthService : ITelegramAuthService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<TelegramAuthService> _logger;

    public TelegramAuthService(IConfiguration configuration, ILogger<TelegramAuthService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<TelegramUser?> ValidateAndGetUserAsync(string initData)
    {
        try
        {
            var botToken = _configuration["Telegram:BotToken"];
            if (string.IsNullOrEmpty(botToken))
            {
                _logger.LogError("BotToken не настроен в конфигурации");
                return null;
            }

            if (!ValidateInitData(initData, botToken))
            {
                _logger.LogWarning("Невалидные данные initData");
                return null;
            }

            var initDataObj = ParseInitData(initData);
            if (initDataObj?.User == null)
            {
                _logger.LogWarning("Пользователь не найден в initData");
                return null;
            }

            // Проверка времени (данные не должны быть старше 24 часов)
            var authDate = DateTimeOffset.FromUnixTimeSeconds(initDataObj.AuthDate);
            if (DateTimeOffset.UtcNow - authDate > TimeSpan.FromHours(24))
            {
                _logger.LogWarning("Данные аутентификации устарели");
                return null;
            }

            return initDataObj.User;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при валидации данных Telegram");
            return null;
        }
    }

    public bool ValidateInitData(string initData, string botToken)
    {
        try
        {
            var parsedData = ParseInitDataString(initData);
            if (!parsedData.ContainsKey("hash"))
            {
                return false;
            }

            var receivedHash = parsedData["hash"];
            parsedData.Remove("hash");

            // Создаем секретный ключ из bot token
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes("WebAppData"));
            var secretKey = hmac.ComputeHash(Encoding.UTF8.GetBytes(botToken));

            // Создаем строку для проверки
            var dataCheckString = string.Join("\n", parsedData
                .OrderBy(kvp => kvp.Key)
                .Select(kvp => $"{kvp.Key}={kvp.Value}"));

            // Вычисляем хеш
            using var hmacSha256 = new HMACSHA256(secretKey);
            var calculatedHash = BitConverter.ToString(hmacSha256.ComputeHash(Encoding.UTF8.GetBytes(dataCheckString)))
                .Replace("-", "")
                .ToLower();

            return calculatedHash == receivedHash.ToLower();
        }
        catch
        {
            return false;
        }
    }

    private TelegramInitData? ParseInitData(string initData)
    {
        try
        {
            var parsedData = ParseInitDataString(initData);
            
            var initDataObj = new TelegramInitData
            {
                Hash = parsedData.GetValueOrDefault("hash", string.Empty),
                AuthDate = long.Parse(parsedData.GetValueOrDefault("auth_date", "0"))
            };

            if (parsedData.ContainsKey("query_id"))
            {
                initDataObj.QueryId = parsedData["query_id"];
            }

            if (parsedData.ContainsKey("start_param"))
            {
                initDataObj.StartParam = parsedData["start_param"];
            }

            if (parsedData.ContainsKey("user"))
            {
                var userJson = parsedData["user"];
                initDataObj.User = JsonSerializer.Deserialize<TelegramUser>(userJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }

            return initDataObj;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при парсинге initData");
            return null;
        }
    }

    private Dictionary<string, string> ParseInitDataString(string initData)
    {
        var result = new Dictionary<string, string>();
        var pairs = initData.Split('&');

        foreach (var pair in pairs)
        {
            var keyValue = pair.Split('=', 2);
            if (keyValue.Length == 2)
            {
                result[WebUtility.UrlDecode(keyValue[0])] = WebUtility.UrlDecode(keyValue[1]);
            }
        }

        return result;
    }
}

