function allowOnlyNumbers(evt) {
    var charCode = evt.which ? evt.which : evt.keyCode;
    if (charCode !== 8 && charCode !== 9 && (charCode < 48 || charCode > 57)) {
        evt.preventDefault();
    }
}

function allowDecimalNumbers(evt, input) {
    var charCode = evt.which ? evt.which : evt.keyCode;

    // Allow Backspace, Tab
    if (charCode === 8 || charCode === 9) return;

    // Allow dot only once
    if (charCode === 46) {
        if (input.value.includes('.')) {
            evt.preventDefault();
        }
        return;
    }

    // Allow numbers
    if (charCode < 48 || charCode > 57) {
        evt.preventDefault();
    }
}

function initializeDatePicker(clientId) {
    var element = $("#" + clientId);
    if (element.length) {
        element.datepicker({
            dateFormat: 'dd/mm/y',
            changeMonth: true,
            changeYear: true,
            yearRange: "1900:+10"
        });
    }
}