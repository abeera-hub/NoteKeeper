// Small client-side helper: prevent accidental double submission of forms.
document.querySelectorAll('form').forEach(form => {
    // AJAX forms (data-ajax-form) manage their own button state.
    if (form.hasAttribute('data-ajax-form')) {
        return;
    }

    form.addEventListener('submit', event => {
        // The user pressed Cancel on a "Delete?" question.
        if (event.defaultPrevented) {
            return;
        }

        const button = form.querySelector('button[type="submit"]');
        if (button && form.checkValidity()) {
            button.dataset.originalText = button.innerText;
            button.disabled = true;
            button.innerText = 'Please wait...';
        }
    });
});

// Re-enable buttons when the browser's Back button restores a page.
window.addEventListener('pageshow', () => {
    document.querySelectorAll('button[data-original-text]').forEach(button => {
        button.disabled = false;
        button.innerText = button.dataset.originalText;
    });
});
