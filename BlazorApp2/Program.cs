using BlazorApp2.Components;
using BlazorApp2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Добавляем сервисы для Telegram Mini App
builder.Services.AddScoped<ITelegramAuthService, TelegramAuthService>();

// Добавляем контроллеры для API
builder.Services.AddControllers();

// Добавляем HttpClient для компонентов
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Добавляем маршруты для API контроллеров
app.MapControllers();

app.Run();
