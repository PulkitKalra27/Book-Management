const allcheckbox = document.getElementById('selectAll');
const checkboxes = document.querySelectorAll('.box-checkbox');
const deletebtn = document.getElementById('btnBulkDelete');
const count = document.getElementById("selectedcount");
function BtnDisability() {
	const anychecked = Array.from(checkboxes).filter(cb => cb.checked);
	// const anychecked = Array.from(checkboxes).some(cb=>cb.checked).length;
	const totalcount = anychecked.length;
	count.textContent = totalcount;
	deletebtn.disabled = !anychecked;
}

allcheckbox.addEventListener('change', function () {

	for (var checkbox of checkboxes) {
		checkbox.checked = this.checked;
	}
	BtnDisability();
});
checkboxes.forEach(cb => {
	cb.addEventListener('change', BtnDisability);
});