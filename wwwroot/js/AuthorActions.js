function ConfirmAuthorAction(authorId, actionType, authorname) {
    const isDelete = actionType.toLowerCase() === 'delete';
    const titletxt = isDelete ? "Are you sure?" : "Authorize Access?";
    const bodytxt = isDelete ? `Delete the author: ${authorname}` : `Generate the Token for: ${authorname}`;
    const confirmButtonText = isDelete ? "Yes, Delete it" : "Yes, Authorize";
    const confirmButtonColor = isDelete ? "#dc3545" : "#ffc107";

    Swal.fire({
        title: titletxt,
        text: bodytxt,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: confirmButtonColor,
        cancelButtonColor: '#6c757d',
        confirmButtonText: confirmButtonText
    }).then((result) => {
        if (result.isConfirmed) {
            if (isDelete) {
                document.getElementById('deleteAuthorIdHidden').value = authorId;
                document.getElementById('globalDeleteForm').submit();
            }
            else {
                document.getElementById('AuthorizeAuthorIdHidden').value = authorId;
                document.getElementById('globalAuthorizeForm').submit();
            }
            Swal.fire({
                title: 'Success ✓',
                text: 'Process Completed',
                icon: 'success',
                timer: 10000,
                timerProgressBar: true,
                showConfirmButton: false
            });
        }
    });
}

$(document).ready(function () {
    const url = new URLSearchParams(window.location.search);
    const action = url.get('actionType');

    if (action === 'Details') { 
        $('#DetailsView').removeClass('d-none');
        $('.btnhide').hide();
        $('#btnshow').removeClass('d-none');
        $('.toggle-input').prop('readonly', true).removeClass('form-control');
        // document.getElementById('DetailsView').classList.remove('d-none');
        // const hidebtns = document.querySelectorAll('.btnhide');
        // hidebtns.forEach(Button => {
        //     Button.classList.add('d-none');
        // });
        // document.getElementById('btnshow').classList.remove('d-none');
        // const inputs = document.querySelectorAll('.toggle-input');
        // inputs.forEach(input => {
        //     input.readOnly = true;
        //     input.classList.remove('form-control');
        // });
    }
});

function EditMode() {
    $('.toggle-input').prop('readonly', false).addClass('form-control');
    $('.btnhide').show();
    $('#btnshow').addClass('d-none');
    $('#DetailsView').addClass('d-none')
    // const inputs = document.querySelectorAll('.toggle-input');
    // inputs.forEach(input => {
    //     input.readOnly = false;
    //     input.classList.add('form-control');
    // });
    // const hidebtns = document.querySelectorAll('.btnhide');
    // hidebtns.forEach(Button => {
    //     Button.classList.remove('d-none');
    // });
    // document.getElementById('btnshow').classList.add('d-none');
}

 