// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {
    const navbar = document.querySelector(".stx-navbar");

    // 1. Scroll par navbar shrink + glass shadow
    if (navbar) {
        const handleScroll = () => {
            if (window.scrollY > 40) {
                navbar.classList.add("navbar-scrolled");
            } else {
                navbar.classList.remove("navbar-scrolled");
            }
        };
        window.addEventListener("scroll", handleScroll, { passive: true });
        handleScroll();
    }

    // 2. Current page ke link ko automatically active highlight karna
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll(".stx-navbar .nav-link").forEach(link => {
        const href = (link.getAttribute("href") || "").toLowerCase();
        if (href === currentPath || (href !== "/" && currentPath.startsWith(href))) {
            link.classList.add("active");
        }
    });
});