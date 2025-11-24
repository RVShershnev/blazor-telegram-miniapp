using Microsoft.AspNetCore.Mvc;
using BlazorApp2.Services;

namespace BlazorApp2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelegramAuthController : ControllerBase
{
    private readonly ITelegramAuthService _telegramAuthService;
    private readonly ILogger<TelegramAuthController> _logger;

    public TelegramAuthController(
        ITelegramAuthService telegramAuthService,
        ILogger<TelegramAuthController> logger)
    {
        _telegramAuthService = telegramAuthService;
        _logger = logger;
    }

    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] ValidateRequest request)
    {
        if (string.IsNullOrEmpty(request.InitData))
        {
            return BadRequest(new { error = "InitData is required" });
        }

        var user = await _telegramAuthService.ValidateAndGetUserAsync(request.InitData);
        
        if (user == null)
        {
            return Unauthorized(new { error = "Invalid authentication data" });
        }

        // Здесь можно создать сессию или JWT токен для пользователя
        // Для простоты возвращаем данные пользователя
        return Ok(new
        {
            success = true,
            user = new
            {
                id = user.Id,
                firstName = user.FirstName,
                lastName = user.LastName,
                username = user.Username,
                languageCode = user.LanguageCode,
                isPremium = user.IsPremium,
                photoUrl = user.PhotoUrl
            }
        });
    }

    public class ValidateRequest
    {
        public string InitData { get; set; } = string.Empty;
    }
}

