document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById("imageModal");
    const modalImg = document.getElementById("modalImg");
    const closeModal = document.querySelector(".modal-close");

    // Открытие модального окна по клику на изображение
    document.querySelectorAll(".clickable-image").forEach(img => {
        img.addEventListener("click", function () {
            modal.style.display = "flex";
            modalImg.src = this.src;
        });
    });

    // Закрытие модального окна
    closeModal.addEventListener("click", function () {
        modal.style.display = "none";
    });

    modal.addEventListener("click", function (event) {
        if (event.target === modal) {
            modal.style.display = "none";
        }
    });

    // Функция увеличения изображения
    modalImg.addEventListener("click", function () {
        if (this.style.transform === "scale(2)") {
            this.style.transform = "scale(1)";
        } else {
            this.style.transform = "scale(2)";
        }
        this.style.transition = "transform 0.3s ease";
    });




});

