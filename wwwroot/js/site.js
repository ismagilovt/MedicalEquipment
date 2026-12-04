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
