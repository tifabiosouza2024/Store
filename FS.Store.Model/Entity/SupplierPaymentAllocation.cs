using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace FS.Store.Model.Entity
{
    [Table("supplier_payment_allocation")]
    public class SupplierPaymentAllocation : BaseEntity<long>
    {
        [Column("amount", TypeName = "decimal(18,2)")]
        [Comment("Valor do pagamento")]
        public decimal Amount { get; set; }

        [ForeignKey("supplier_payment_id")]
        [Column("supplier_payment_id")]
        public long SupplierPaymentId { get; set; }
        public virtual SupplierPayment SupplierPayment { get; set; } = null!;

        [ForeignKey("supplier_invoice_id")]
        [Column("supplier_invoice_id")]
        public long SupplierInvoiceId { get; set; }
        public virtual SupplierInvoice SupplierInvoice { get; set; } = null!;

    }
}
