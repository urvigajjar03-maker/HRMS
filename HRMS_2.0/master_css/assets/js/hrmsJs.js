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

//function initializeDatePicker(clientId) {
//    var element = $("#" + clientId);
//    if (element.length) {
//        element.datepicker({
//            dateFormat: 'dd/mm/yy',
//            changeMonth: true,
//            changeYear: true,
//            yearRange: "1900:+10",
//            onSelect: function (dateText, inst) {
//                // Display selected date in textbox
//                $(this).val(dateText);
//                // Trigger TextChanged event if needed
//                $(this).change();
//            }
//        });

//        // If textbox already has a date value, set it in datepicker
//        var currentDate = element.val();
//        if (currentDate) {
//            try {
//                var date = $.datepicker.parseDate('dd/mm/yy', currentDate);
//                element.datepicker("setDate", date);
//            } catch (e) {
//                console.log("Invalid date format");
//            }
//        }
//    }
//}

function initializeDatePickerSelected(clientId, hiddenFieldId) {
    var element = $("#" + clientId);
    if (element.length) {
        var disabledDates = $("#" + hiddenFieldId).val();
        disabledDates = disabledDates ? disabledDates.split(',') : [];
        element.datepicker({

            dateFormat: 'dd/mm/y',
            changeMonth: true,
            changeYear: true,
            yearRange: "1900:+10",

            beforeShowDay: function (date) {

                var dd = String(date.getDate()).padStart(2, '0');
                var mm = String(date.getMonth() + 1).padStart(2, '0');
                var yy = String(date.getFullYear()).slice(-2);

                //var formattedDate = dd + '/' + mm + '/' + yy;
                var formattedDate = dd + '-' + mm + '-' + yy;

                if (disabledDates.includes(formattedDate)) {

                    return [false, "locked-date", "Attendance Locked"];
                }

                return [true, "", ""];
            }
        });
    }
}

// ======================
// Common Loader Handling
// ======================

$(document).ready(function () {

    // Show loader only for elements having .show-loader
    $(document).on("click", ".show-loader", function (e) {
        if ($(this).prop("disabled")) {
            return;
        }
        $("#pageLoader").show();
    });

    $(document).on("change", ".loader-control, .loader-control input[type=radio]",
        function () { $("#pageLoader").show(); }
    );

    // RadioButtonList loader
    //$(document).on("change", ".radio-loader input[type=radio]", function () {
    //    $("#pageLoader").show();
    //});

    //// Textbox loader
    //$(document).on("change", ".text-loader", function () {
    //    $("#pageLoader").show();
    //});

    //$(document).on("change", ".dropdown-loader", function () {
    //    $("#pageLoader").show();
    //});
});

// Global functions
function showLoader() {
    $("#pageLoader").show();
}

function hideLoader() {
    $("#pageLoader").hide();
}