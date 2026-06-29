// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-collapse-target]").forEach((toggle) => {
        const targetSelector = toggle.getAttribute("data-collapse-target");
        const target = targetSelector ? document.querySelector(targetSelector) : null;

        if (!target) {
            return;
        }

        toggle.addEventListener("click", () => {
            const isOpen = target.classList.toggle("show");
            toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
        });
    });
});
