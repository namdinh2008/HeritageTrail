document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("form[onsubmit]").forEach(form => {
        form.addEventListener("submit", event => {
            if (!confirm("Are you sure you want to perform this action?")) event.preventDefault();
        });
    });
});
