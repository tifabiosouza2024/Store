using FS.Store.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FS.Store.Model.Entity
{
    [Table("supplier_payment")]
    public class SupplierPayment : BaseEntity<long>
    {
        [Column("paid_at", TypeName = "datetime(0)")]
        [Comment("Data/Hora do pagamento")]
        [DataType(DataType.DateTime)]
        public DateTime PaidAt { get; set; }

        [Column("amount", TypeName = "decimal(18,2)")]
        [Comment("Valor total pago ao fornecedor")]
        public decimal Amount { get; set; }

        [Column("notes")]
        [Comment("Observações")]
        [StringLength(255)]
        public string? Notes { get; set; }

        [Column("payment_method")]
        [Comment("Forma de Pagamento")]
        public PaymentMethodEnum PaymentMethod { get; set; }

        [ForeignKey("supplier_id")]
        [Column("supplier_id")]
        [Comment("ID do fornecedor")]
        public long SupplierId { get; set; }
        public virtual Supplier Supplier { get; set; } = null!;

        [Column("changed_by_user_id")]
        [ForeignKey("changed_by_user_id")]
        [Comment("ID do Usuário que alterou o caixa")]
        public Guid? ChangedByUserId { get; set; }
        public virtual User? ChangedByUser { get; set; }

        [Column("created_by_user_id")]
        [ForeignKey("created_by_user_id")]
        [Comment("Usuário que criou a movimentação")]
        public Guid CreatedByUserId { get; set; }
        public virtual User? CreatedByUser { get; set; }

        [Column("operation_id")]
        [ForeignKey("operation_id")]
        [Comment("ID da Operação")]
        public Guid OperationId { get; set; }
        public virtual Operation? Operation { get; set; }
        public virtual ICollection<SupplierPaymentAllocation>? Allocations { get; set; }
    }
}
