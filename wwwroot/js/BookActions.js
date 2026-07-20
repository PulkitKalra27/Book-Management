function ConfirmBookAction(bookId, actionType, bookTitle)
{
    const isDelete = actionType.toLowerCase() === 'delete';
    const titletxt = isDelete ? "Are you sure?" : "Publish this book?";
    const bodytxt = isDelete ? `Delete the "${bookTitle}" book.` : `Publish this "${bookTitle}" book.`;
    const confirmButtonText = isDelete ? 'Yes, Delete it' : 'Yes, Publish it';
    const confirmButtonColor = isDelete ? '#dc3545' : '#212529';

    Swal.fire({
        title: titletxt,
        text: bodytxt,
        icon: isDelete ? 'warning' : 'question',
        showCancelButton: true,
        confirmButtonColor: confirmButtonColor,
        cancelButtonColor: '#6c757d',
        confirmButtonText: confirmButtonText
    }).then((result) => {
        if (result.isConfirmed) {
            if (isDelete) {
                document.getElementById('deleteBookIdHidden').value = bookId;
                document.getElementById('globalDeleteForm').submit();
            } else {
                document.getElementById('publishBookIdHidden').value = bookId;
                document.getElementById('globalPublishForm').submit();
            }
        }
    });
}