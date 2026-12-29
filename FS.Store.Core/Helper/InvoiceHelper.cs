using FS.Store.Core.Exceptions;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Dtos.SupplierPayment;
using FS.Store.Model.Entity;

namespace FS.Store.Core.Helper
{
    public class InvoiceHelper(ISupplierInvoiceService supplierInvoiceService
        , ISupplierPaymentService supplierPaymentService
        , CurrentUserHelper currentUserHelper)
    {

        public async Task PayAnInvoice(RegisterSuplierPaymentDto paymentDto)
        {
            decimal totalOpenInvoicesAmount = await supplierInvoiceService.GetTotalOpenInvoicesAmountAsync(paymentDto.SupplierId);
            ServiceException.ThrowIf(totalOpenInvoicesAmount < paymentDto.Amount, "O valor do pagamento é maior que o total de notas em aberto");

            var payment = new SupplierPayment
            {
                SupplierId = paymentDto.SupplierId,
                Amount = paymentDto.Amount,
                CreatedByUserId = currentUserHelper.UserId,
                Notes = paymentDto.Notes,
                OperationId = currentUserHelper.CurrentOperationId,
                PaidAt = paymentDto.Date,
                PaymentMethod = paymentDto.PaymentMethod,
                Allocations = []
            };

            decimal remainingPaymentAmountToPay = paymentDto.Amount;
            IEnumerable<SupplierInvoice>? invoices = await supplierInvoiceService.GetOldestOpenInvoiceAsync(paymentDto.SupplierId);
            ServiceException.ThrowIfNull(invoices, "Não há notas pendentes para abater o pagamento");
            int x = 0;
            while (remainingPaymentAmountToPay > 0)
            {
                var invoice = invoices?.ElementAt(x);
                ServiceException.ThrowIfNull(invoice, "Nota não encontrada para abater o pagamento");
                SupplierPaymentAllocation allocation = new()
                {
                    SupplierInvoiceId = invoice.Id
                };

                if (remainingPaymentAmountToPay >= invoice.RemainingAmount)
                {
                    allocation.Amount = invoice.RemainingAmount;
                    invoice.Status = Model.Enums.SupplierInvoiceStatusEnum.Paid;
                }
                else
                {
                    allocation.Amount = remainingPaymentAmountToPay;
                    invoice.Status = Model.Enums.SupplierInvoiceStatusEnum.PartiallyPaid;
                }

                remainingPaymentAmountToPay -= allocation.Amount;
                payment.Allocations.Add(allocation);
                x++;
            }
            await supplierPaymentService.AddOrUpdateAsync(payment);

        }
    }
}
