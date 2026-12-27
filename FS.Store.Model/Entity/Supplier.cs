using FS.Store.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FS.Store.Model.Entity
{
    [Table("suppliers")]
    public class Supplier : BaseEntity<long>
    {
        [Column("legal_name")]
        [StringLength(255)]
        [Comment("Razão social do fornecedor")]
        public string? LegalName { get; set; }

        [Column("trade_name")]
        [StringLength(255)]
        [Comment("Nome fantasia do fornecedor")]
        public string TradeName { get; set; } = null!;

        [Column("person_type")]
        [Comment("Tipo de pessoa (Física ou Jurídica)")]
        public PersonTypeEnum PersonType { get; set; }

        [Column("phone")]
        [StringLength(20)]
        [Comment("Telefone do fornecedor")]
        public string? Phone { get; set; }

        [Column("email")]
        [StringLength(255)]
        [Comment("Email do fornecedor")]
        public string? Email { get; set; }

        [Column("tax_id")]
        [StringLength(20)]
        [Comment("CPF ou CNPJ do fornecedor")]
        public string? TaxId { get; set; }

        public virtual ICollection<SupplierContact>? SupplierContacts { get; set; }
        public virtual ICollection<SupplierInvoice>? Invoices { get; set; }
        public virtual ICollection<SupplierPayment>? Payments { get; set; }


        [Column("operation_id")]
        [ForeignKey("operation_id")]
        [Comment("ID da Operação")]
        public Guid OperationId { get; set; }
        public virtual Operation? Operation { get; set; }

        [Column("created_by_user_id")]
        [ForeignKey("created_by_user_id")]
        [Comment("ID do Usuário que cadastrou o fornecedor")]
        public Guid CreatedByUserId { get; set; }
        public virtual User? CreatedByUser { get; set; }

        [Column("changed_by_user_id")]
        [ForeignKey("changed_by_user_id")]
        [Comment("ID do Usuário que alterou o fornecedor")]
        public Guid? ChangedByUserId { get; set; }
        public virtual User? ChangedByUser { get; set; }
    }
}
