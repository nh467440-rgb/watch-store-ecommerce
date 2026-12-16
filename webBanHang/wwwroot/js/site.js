document.addEventListener("DOMContentLoaded", () => {

    // focus input đầu tiên
    const firstInput = document.querySelector("input");
    if (firstInput) firstInput.focus();

    // xác nhận xóa danh mục
    const deleteBtns = document.querySelectorAll(".btn-delete");
    deleteBtns.forEach(btn => {
        btn.addEventListener("click", e => {
            if (!confirm("Bạn có chắc muốn xóa danh mục này?")) {
                e.preventDefault();
            }
        });
    });

});

/// quickview

// 🔥 QUICK VIEW - CLICK ẢNH
// ✅ EVENT GLOBAL - LUÔN CHẠY
document.addEventListener("click", function (e) {

    // CLICK THUMB
    if (e.target.classList.contains("thumb-img")) {

        const wrapper = e.target.closest(".detail-wrapper");
        if (!wrapper) return;

        const main = wrapper.querySelector(".mainImage");

        if (main) {
            main.src = e.target.src;
        }

        wrapper.querySelectorAll(".thumb-img").forEach(i => {
            i.classList.remove("active");
        });

        e.target.classList.add("active");
    }

});