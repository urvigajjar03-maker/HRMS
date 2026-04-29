$(document).ready(function () {

    $('#tblAttendance').DataTable({
        ajax: {
            url: "Dashboard.aspx/GetAttendance",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: function () {
                return JSON.stringify({ EmployeeRowID: 1 }); // pass dynamic
            },
            dataSrc: function (json) {
                return JSON.parse(json.d);
            }
        },

        columns: [
            { data: "SrNo" },
            { data: "AttnDate" },
            { data: "Day" },

            {
                data: null,
                render: function (data, type, row) {
                    return generateInTime(row);
                }
            },

            {
                data: null,
                render: function (data, type, row) {
                    return generateOutTime(row);
                }
            },

            { data: "DateOfAppln" },
            { data: "ApplnNo" },
            { data: "ApplnStatus" }
        ],

        createdRow: function (row, data) {

            if (data.InTimeColor)
                $('td:eq(3)', row).css('background-color', data.InTimeColor);

            if (data.OutTimeColor)
                $('td:eq(4)', row).css('background-color', data.OutTimeColor);
        }
    });
});


function generateInTime(row) {

    let text = row.InTime || "";
    let show = false;

    if (row.ApplnStatus === "Application awaited") {

        if (row.InTimeColor === "Red") {
            show = true;
            if (!text) text = "Submit Application";
        }
    }
    else if (row.ApplnStatus === "Decision awaited") {

        if (row.InTimeColor === "Yellow") {
            show = true;
            text = text || "Check Application";
        }
    }
    else {

        if (row.InTimeColor === "Red") {
            show = true;
            if (!text) text = "Submit Application";
        }
    }

    if (show) {
        return `<a href="#" onclick="handleCommand('Intime','${encode(row)}')">${text}</a>`;
    }
    return `<span>${text}</span>`;
}


function generateOutTime(row) {

    let text = row.OutTime || "";
    let show = false;

    if (row.ApplnStatus === "Application awaited") {

        if (row.OutTimeColor === "Red") {
            show = true;
            if (!text) text = "Submit Application";
        }
    }
    else if (row.ApplnStatus === "Decision awaited") {

        if (row.OutTimeColor === "Yellow") {
            show = true;
            text = text || "Check Application";
        }
    }
    else {

        if (row.OutTimeColor === "Red") {
            show = true;
            if (!text) text = "Submit Application";
        }
    }

    if (show) {
        return `<a href="#" onclick="handleCommand('OutTime','${encode(row)}')">${text}</a>`;
    }
    return `<span>${text}</span>`;
}


function encode(row) {
    return `${row.OutTime}|${row.InTime}|${row.AttnDate}|${row.ApplnStatus}|${row.OutTimeColor}|${row.InTimeColor}|${row.ApplnNo}`;
}


function handleCommand(type, arg) {

    let data = arg.split('|');

    let OutTime = data[0];
    let InTime = data[1];
    let date = data[2];
    let applnFor = data[3];
    let outColor = data[4];
    let inColor = data[5];
    let appNo = data[6];

    $('#lblAppDate').text(date);

    if (type === "Intime") {

        if (inColor === "Red") {

            if (OutTime !== "" && InTime === "") {
                console.log("No Punch");
            }

            if (InTime < "10:00") {
                console.log("OnDuty");
            } else {
                console.log("Both");
            }
        }

        else if (inColor === "Yellow") {

            if (applnFor.includes("Leave")) {
                window.location = `LeaveApplicationForm.aspx?Status=Leave&AppDate=${date}&AppNumber=${appNo}`;
            }
        }
    }

    if (type === "OutTime") {

        if (outColor === "Red") {
            console.log("OnDuty");
        }

        else if (outColor === "Yellow") {
            if (applnFor.includes("Leave")) {
                window.location = `LeaveApplicationForm.aspx?Status=Leave&AppDate=${date}&AppNumber=${appNo}`;
            }
        }
    }

    openModal();
}


function openModal() {
    $('#myModalAtt1').show();
}