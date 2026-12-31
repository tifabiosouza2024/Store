$('#SupplierId').on('change', function () {
    console.log($(this).val())
    httpRequest({
        url: '/api/Supplier/GetTotalOpenInvoicesAmount',
        method: 'POST',
        data: {
            SupplierId: $(this).val()
        },
        success: function (response) {
            console.log(response.data.totalOpenInvoicesAmount);
            $('#TotalAmountDue').inputmask('setvalue', response.data.totalOpenInvoicesAmount);
        }
    });
})