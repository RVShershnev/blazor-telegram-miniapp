using BlazorApp2.Models;

namespace BlazorApp2.Services;

public interface ITelegramAuthService
{
    Task<TelegramUser?> ValidateAndGetUserAsync(string initData);
    bool ValidateInitData(string initData, string botToken);
}

