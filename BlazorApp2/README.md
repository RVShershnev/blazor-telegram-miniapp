# Настройка Telegram Mini App

## Шаги настройки

### 1. Создание бота в Telegram

1. Откройте [@BotFather](https://t.me/BotFather) в Telegram
2. Отправьте команду `/newbot`
3. Следуйте инструкциям для создания бота
4. Сохраните полученный **Bot Token**

### 2. Настройка конфигурации

Откройте файл `appsettings.json` и замените `YOUR_BOT_TOKEN_HERE` на ваш Bot Token:

```json
{
  "Telegram": {
    "BotToken": "1234567890:ABCdefGHIjklMNOpqrsTUVwxyz"
  }
}
```

### 3. Создание Mini App

1. Откройте [@BotFather](https://t.me/BotFather)
2. Отправьте команду `/newapp`
3. Выберите вашего бота
4. Укажите название и описание приложения
5. Загрузите иконку (опционально)
6. Укажите URL вашего приложения (например: `https://yourdomain.com/telegram-auth`)
7. Сохраните полученную ссылку на Mini App

### 4. Использование

1. Откройте Mini App через Telegram
2. Перейдите на страницу `/telegram-auth`
3. Нажмите кнопку "Войти через Telegram"
4. Данные пользователя будут автоматически валидированы и отображены

## API Endpoints

### POST /api/telegramauth/validate

Валидирует данные от Telegram Web App и возвращает информацию о пользователе.

**Request Body:**
```json
{
  "initData": "query_id=AAHdF6IQAAAAAN0XohDhrOrc&user=%7B%22id%22%3A279058397%2C%22first_name%22%3A%22Vladislav%22%2C%22last_name%22%3A%22Kibenko%22%2C%22username%22%3A%22vdkfrost%22%2C%22language_code%22%3A%22ru%22%7D&auth_date=1662771648&hash=c16b7d1a2d8723c43c90f33e1a15e10e0a001f8b3c0c0c0c0c0c0c0c0c0c0c0"
}
```

**Response:**
```json
{
  "success": true,
  "user": {
    "id": 279058397,
    "firstName": "Vladislav",
    "lastName": "Kibenko",
    "username": "vdkfrost",
    "languageCode": "ru",
    "isPremium": false,
    "photoUrl": null
  }
}
```

## Компоненты

### TelegramAuth.razor

Страница аутентификации через Telegram. Автоматически определяет, открыто ли приложение через Telegram, и отображает интерфейс входа.

### TelegramAuthService

Сервис для валидации данных от Telegram Web App:
- Проверяет подпись данных используя Bot Token
- Извлекает информацию о пользователе
- Валидирует время аутентификации (данные не должны быть старше 24 часов)

## Безопасность

- Bot Token хранится в `appsettings.json` (для production используйте User Secrets или Azure Key Vault)
- Все данные от Telegram валидируются криптографически
- Проверяется время аутентификации для предотвращения повторного использования старых данных

