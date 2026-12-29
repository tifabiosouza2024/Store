using FS.Store.Model.Enums;

namespace FS.Store.Model.Dtos.SupplierPayment
{
    public class RegisterSuplierPaymentDto
    {
        public long SupplierId { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public decimal Amount { get; set; }

        public decimal TotalAmountDue { get; set; }

        public string? Notes { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }

    }
}
