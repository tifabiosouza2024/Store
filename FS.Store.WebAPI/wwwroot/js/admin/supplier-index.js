$(document).ready(function () {
    $('#lbl-amount-due').html("Saldo Devedor (<b>" + $('#SupplierId').find('option:selected').text() + "</b>)");
})