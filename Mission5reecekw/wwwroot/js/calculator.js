// Wait for the document to be ready
$(document).ready(function () {
    $("#calculateBtn").click(function () {
        // Get values
        var hours = parseFloat($("#hoursInput").val());
        var rate = parseFloat($("#rate").val());

        // Validation: Positive number check 
        if (isNaN(hours) || hours <= 0 || hours % 1 !== 0) {
            alert("Please enter a valid positive integer for number of hours.");
            $("#totalOutput").text(""); // Clear previous output
            return;
        }

        // Calculation
        var total = hours * rate;

        // Output formatting as currency
        $("#totalOutput").text("$" + total.toFixed(2));
    });
});