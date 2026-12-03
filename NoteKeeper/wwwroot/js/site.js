// Small client-side helper: prevent accidental double submission of forms.
document.querySelectorAll('form').forEach(form => {
    // AJAX forms (data-ajax-form) manage their own button state.
    if (form.hasAttribute('data-ajax-form')) {
        return;
    }

    form.addEventListener('submit', () => {
        const button = form.querySelector('button[type="submit"]');
        if (button && form.checkValidity()) {
            button.dataset.originalText = button.innerText;
            button.disabled = true;
            button.innerText = 'Please wait...';
        }
    });
});