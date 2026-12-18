const selected_address = document.getElementById("selected-address");
const modal_address = document.getElementById("modal-address");
const close_modal = document.getElementById("close-modal");

selected_address.addEventListener("click", function () {

    console.log("دکمه انتخاب آدرس کلیک شد!");

    modal_address.classList.remove("hidden");
    modal_address.classList.add("flex");

    console.log(modal_address.className);
    console.log(getComputedStyle(modal_address).display);

});


close_modal.addEventListener("click", function () {

    modal_address.classList.remove("flex");
    modal_address.classList.add("hidden");

});