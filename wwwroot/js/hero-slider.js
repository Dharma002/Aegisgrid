document.addEventListener("DOMContentLoaded", () => {
    const cards = document.querySelectorAll(".hero-card");
    if (!cards.length) return;

    const heroSection = document.getElementById("heroSection");
    const heroTitle = document.getElementById("heroTitle");
    const heroSubtitle = document.getElementById("heroSubtitle");
    const progressFill = document.getElementById("heroProgress");
    const counter = document.getElementById("slideCounter");

    let currentIndex = 0;
    const total = cards.length;
    let autoPlay = setInterval(() => goToSlide((currentIndex + 1) % total), 5000);

    function goToSlide(index) {
        currentIndex = index;
        const card = cards[index];

        cards.forEach(c => c.classList.remove("active"));
        card.classList.add("active");

        // Smooth text fade animation
        heroTitle.classList.add("fade-out");
        heroSubtitle.classList.add("fade-out");

        setTimeout(() => {
            heroSection.style.backgroundImage = `url('${card.dataset.bg}')`;
            heroTitle.textContent = card.dataset.title;
            heroSubtitle.textContent = card.dataset.subtitle;
            heroTitle.classList.remove("fade-out");
            heroSubtitle.classList.remove("fade-out");
        }, 250);

        progressFill.style.width = `${((index + 1) / total) * 100}%`;
        counter.textContent = `${String(index + 1).padStart(2, '0')} / ${String(total).padStart(2, '0')}`;
    }

    cards.forEach((card, idx) => {
        card.addEventListener("click", () => {
            clearInterval(autoPlay);
            goToSlide(idx);
        });
    });

    document.getElementById("prevSlide")?.addEventListener("click", () => {
        clearInterval(autoPlay);
        goToSlide((currentIndex - 1 + total) % total);
    });

    document.getElementById("nextSlide")?.addEventListener("click", () => {
        clearInterval(autoPlay);
        goToSlide((currentIndex + 1) % total);
    });
});