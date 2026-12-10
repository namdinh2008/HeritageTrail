document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("form[onsubmit]").forEach(form => {
        form.addEventListener("submit", event => {
            if (!confirm("Bạn có chắc chắn muốn thực hiện thao tác này?")) event.preventDefault();
        });
    });
});
