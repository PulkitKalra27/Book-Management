// document.addEventListener("DOMContentLoaded", function () {
//     const input = document.getElementById("searchbar");
//     const menu = document.getElementById("searchbarmenu");
//     if (input && menu) {
//         const originalOptions = Array.from(menu.options);
//         input.addEventListener("input", function () {
//             const text = input.value.toLowerCase().trim();
//             menu.innerHTML = "";
//             if (originalOptions[0]) {
//                 menu.appendChild(originalOptions[0]);
//             }
//             for (let i = 1; i < originalOptions.length; i++) {
//                 const data = originalOptions[i];
//                 const datatext = data.text.toLowerCase();

//                 if (datatext.includes(text)) {
//                     menu.appendChild(data);
//                 }
//             }
//         });
//     }
// });
document.addEventListener("DOMContentLoaded", function () {
    const input = document.getElementById("searchbar");
    const menu = document.getElementById("searchbarmenu");

    if (input && menu) {
        const originalOptions = Array.from(menu.options);

        input.addEventListener("focus", function () {
            menu.style.display = "block";
        });

        input.addEventListener("input", function () {
            const text = input.value.toLowerCase().trim();
            menu.style.display = "block"; 
            menu.innerHTML = "";

            if (originalOptions[0]) {
                menu.appendChild(originalOptions[0]);
            }

            for (let i = 1; i < originalOptions.length; i++) {
                const data = originalOptions[i];
                const datatext = data.text.toLowerCase();

                if (datatext.includes(text)) {
                    menu.appendChild(data);
                }
            }
        });

        menu.addEventListener("change", function () {
            if (menu.selectedIndex >= 0) {
                const selectedOption = menu.options[menu.selectedIndex];

                if (selectedOption.value !== "") {
                    input.value = selectedOption.text;
                } else {
                    input.value = "";
                }
                menu.style.display = "none";
            }
        });

        document.addEventListener("click", function (event) {
            if (!input.contains(event.target) && !menu.contains(event.target)) {
                menu.style.display = "none";
            }
        });
    }
});
