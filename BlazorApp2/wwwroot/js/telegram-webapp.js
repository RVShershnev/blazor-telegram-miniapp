// Telegram Web App API интеграция
let tg = window.Telegram?.WebApp;

export function initialize() {
    if (tg) {
        tg.ready();
        tg.expand();
        
        // Настройка темы
        if (tg.colorScheme === 'dark') {
            document.documentElement.setAttribute('data-bs-theme', 'dark');
        }
        
        // Обработка изменений темы
        tg.onEvent('themeChanged', () => {
            if (tg.colorScheme === 'dark') {
                document.documentElement.setAttribute('data-bs-theme', 'dark');
            } else {
                document.documentElement.removeAttribute('data-bs-theme');
            }
        });
    } else {
        console.warn('Telegram WebApp API не доступен. Убедитесь, что приложение открыто через Telegram.');
    }
}

export function getInitData() {
    if (tg && tg.initData) {
        return tg.initData;
    }
    return null;
}

export function getUser() {
    if (tg && tg.initDataUnsafe && tg.initDataUnsafe.user) {
        return tg.initDataUnsafe.user;
    }
    return null;
}

export function showAlert(message) {
    if (tg) {
        tg.showAlert(message);
    } else {
        alert(message);
    }
}

export function showConfirm(message, callback) {
    if (tg) {
        tg.showConfirm(message, callback);
    } else {
        if (confirm(message)) {
            callback(true);
        } else {
            callback(false);
        }
    }
}

export function close() {
    if (tg) {
        tg.close();
    }
}

export function setHeaderColor(color) {
    if (tg) {
        tg.setHeaderColor(color);
    }
}

export function setBackgroundColor(color) {
    if (tg) {
        tg.setBackgroundColor(color);
    }
}

export function enableClosingConfirmation() {
    if (tg) {
        tg.enableClosingConfirmation();
    }
}

export function disableClosingConfirmation() {
    if (tg) {
        tg.disableClosingConfirmation();
    }
}

export function isExpanded() {
    if (tg) {
        return tg.isExpanded;
    }
    return false;
}

export function viewportHeight() {
    if (tg) {
        return tg.viewportHeight;
    }
    return window.innerHeight;
}

export function viewportStableHeight() {
    if (tg) {
        return tg.viewportStableHeight;
    }
    return window.innerHeight;
}

