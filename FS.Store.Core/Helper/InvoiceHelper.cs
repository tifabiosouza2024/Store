using FS.Store.Core.Exceptions;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.Core.Helper
{
    public class InvoiceHelper(ISupplierInvoiceService supplierInvoiceService
        , ISupplierPaymentService supplierPaymentService
        , ISupplierPaymentAllocationService supplierPaymentAllocationService)
    {

        public async Task PayAnInvoice(SupplierPayment payment)
        {
            // verifica se existe saldo devedor e se o valor do pagamento é menor ou igual ao saldo devedor
            decimal totalOpenInvoicesAmount = await supplierInvoiceService.GetTotalOpenInvoicesAmountAsync(payment.SupplierId);
            ServiceException.ThrowIf(totalOpenInvoicesAmount < payment.Amount, "O valor do pagamento é maior que o total de notas em aberto");

            // salva o payment. O payment deverá salvar o valor total a ser pago
            decimal remainingAmountToPay = payment.Amount;
            while (remainingAmountToPay > 0)
            {
                // verifica se existe nota aberta para realizar o pagamento
                SupplierInvoice? invoice = await supplierInvoiceService.GetOldestOpenInvoiceAsync(payment.SupplierId);
                ServiceException.ThrowIfNull(invoice, "Não há notas pendentes para abater o pagamento");
                // cria o allocation para abater o valor do pagamento nas notas pendentes.
                SupplierPaymentAllocation allocation = new()
                {
                    SupplierInvoiceId = invoice.Id,
                    // aqui deverá ser feito o cálculo para abater o valor restante ou pendente.
                    Amount = payment.Amount,
                    SupplierPaymentId = payment.Id
                };

                // salva o allocation
                await supplierPaymentAllocationService.AddOrUpdateAsync(allocation);
                remainingAmountToPay -= allocation.Amount;
            }
            // salva o payment
            await supplierPaymentService.AddOrUpdateAsync(payment);

        }
    }
}
