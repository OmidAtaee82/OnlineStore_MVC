// filter product
const minRange = document.getElementById("minRange");
const maxRange = document.getElementById("maxRange");

const minPrice = document.getElementById("minPrice");
const maxPrice = document.getElementById("maxPrice");

function updatePrice() {

    let minValue = Number(minRange.value);
    let maxValue = Number(maxRange.value);

    if (minValue > maxValue) {
        minRange.value = maxValue;
        minValue = maxValue;
    }

    minPrice.innerText = minValue + "تومان";
    maxPrice.innerText = maxValue + "تومان";

}

updatePrice();

console.log("omid");

minRange.addEventListener("input", updatePrice);
maxRange.addEventListener("input", updatePrice);



document.querySelectorAll(".add-to-cart-form").forEach(form => {

    form.addEventListener("submit", async function (e) {

        e.preventDefault();

        const formData = new FormData(form);

        const response = await fetch(form.action, {
            method: "POST",
            body: formData
        });

        const result = await response.json();

        if (result.success) {
            const button = form.querySelector("button");

            button.textContent = "به سبد خرید اضافه شد";

            button.disabled = true;

            button.classList.remove("bg-[#005be7]");
            button.classList.add("bg-green-600", "cursor-not-allowed");
        }

    });

});