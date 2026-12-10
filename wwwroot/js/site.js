// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Подсветка полей: filled — заполнено
function updateFieldState(el) {
    if (el.type === 'checkbox') { el.classList.add('filled'); return; }
    if (el.type === 'file') { el.classList.toggle('filled', el.files.length > 0); return; }
    el.classList.toggle('filled', el.value != null && el.value.trim() !== '');
}

document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.form-control, .form-select, .form-check-input').forEach(function (el) {
        updateFieldState(el);
        el.addEventListener('input', function () { updateFieldState(el); });
        el.addEventListener('change', function () { updateFieldState(el); });
    });
});


// Переключение темы с сохранением выбора пользователя
document.addEventListener('DOMContentLoaded', function () {
    const root = document.documentElement;
    const toggle = document.getElementById('themeToggle');
    const icon = document.getElementById('themeToggleIcon');
    if (!toggle || !icon) return;

    let savedTheme = 'light';
    try {
        savedTheme = localStorage.getItem('medicalEquipmentTheme') || 'light';
    } catch (error) {
        // Если хранилище браузера недоступно, используем светлую тему.
    }

    function applyTheme(theme) {
        const isDark = theme === 'dark';
        root.setAttribute('data-theme', isDark ? 'dark' : 'light');
        icon.textContent = isDark ? '☀️' : '🌙';
        toggle.setAttribute('aria-label', isDark ? 'Включить светлую тему' : 'Включить тёмную тему');
        toggle.setAttribute('title', isDark ? 'Включить светлую тему' : 'Включить тёмную тему');
    }

    applyTheme(savedTheme === 'dark' ? 'dark' : 'light');

    toggle.addEventListener('click', function () {
        const nextTheme = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        applyTheme(nextTheme);
        try {
            localStorage.setItem('medicalEquipmentTheme', nextTheme);
        } catch (error) {
            // Тема продолжит работать до закрытия вкладки.
        }
    });
});
