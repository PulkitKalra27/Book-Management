document.addEventListener("DOMContentLoaded", function () {
    const sliderMin = document.getElementById('slider-min')
    const sliderMax = document.getElementById('slider-max')
    const inputMin = document.getElementById('input-min')
    const inputMax = document.getElementById('input-max')

    function realtimeSlider() {
        inputMin.innerText = sliderMin.value;
        inputMax.innerText = sliderMax.value;

    }
    function HandleMinSlider() {
        let minVal = parseInt(sliderMin.value);
        let maxVal = parseInt(sliderMax.value);

        if (minVal >= maxVal) {
            sliderMin.value = maxVal - 50;
        }
        realtimeSlider();
        // inputMin.value = sliderMin.value;

        // inputMin.textContent = this.minVal;
    }
    function HandleMaxSlider() {
        let minVal = parseInt(sliderMin.value);
        let maxVal = parseInt(sliderMax.value);
        if (maxVal <= minVal) {
            sliderMax.value = minVal + 50;

        }
        realtimeSlider();
        // inputMax.value = sliderMax.value;
    }

    sliderMin.addEventListener('input', HandleMinSlider);
    sliderMax.addEventListener('input', HandleMaxSlider);

    realtimeSlider();
    // inputMin.addEventListener('change', function () {
    //     if (parseInt(inputMin.value) < parseInt(sliderMax.value)) {
    //         sliderMin.value = inputMin.value;
    //     } else {
    //         inputMin.value = sliderMin.value;
    //     }
    // });
    // inputMax.addEventListener('change', function () {
    //     if (parseInt(inputMax.value) > parseInt(sliderMin.value)) {
    //         sliderMax.value = inputMax.value;
    //     } else {
    //         inputMax.value = sliderMax.value;
    //     }
    // });

});
function PriceFilter() {
    const min = document.getElementById('slider-min').value;
    const max = document.getElementById('slider-max').value;
    const pagesize = document.getElementById('pageSize').value;
    fetch(`/BookProduct/Index?MinPrice=${min}&MaxPrice=${max}&pageSize=${pagesize}`, {
        headers: { "X-Requested-Width": "XMLHttpRequest" }
    })
        .then(response => {
            if (!response.ok) throw new Error("Network Issue.");
            return response.text(); 
        })
        .then(html => {
            // document.getElementById('product-grid').innerHTML = html;
            const parser = new DOMParser();
            const virtual = parser.parseFromString(html, 'text/html');
            const tableBody = virtual.querySelector("#bulkDeleteForm table tbody").innerHTML;
            const pagination = virtual.querySelector("nav[aria-label='Book Data Page Navigation']");
            document.querySelector("#bulkDeleteForm table tbody").innerHTML = tableBody;
            if (pagination) {
                document.querySelector("nav[aria-label='Book Data Page Navigation']").innerHTML = pagination.innerHTML;
            }

            const modalElement = document.getElementById('pricemodal');
            const modalInstance = bootstrap.Modal.getInstance(modalElement);

            if (modalInstance) {
                modalInstance.hide();
            }
        })
        .catch(err => console.error("Filter failed: ", err));
}   