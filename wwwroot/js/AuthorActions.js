function ConfirmAuthorAction(authorId, actionType, authorname) {
    const isDelete = actionType.toLowerCase() === 'delete';
    const titletxt = "Are you sure?";
    const bodytxt = `Delete the author :"${authorname}" `;
    const confirmButtonText ='Yes, Delete it';
    const confirmButtonColor ='#dc3545';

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
        }
    });
}