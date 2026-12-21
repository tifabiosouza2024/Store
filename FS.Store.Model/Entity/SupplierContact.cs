using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FS.Store.Model.Entity
{
    [Table("supplier_contacts")]
    public class SupplierContact : BaseEntity<long>
    {
        [Column("name")]
        [StringLength(255)]
        [Comment("Nome do contato")]
        public string Name { get; set; } = null!;

        [Column("phone")]
        [StringLength(20)]
        [Comment("Telefone do contato")]
        public string? Phone { get; set; }

        [Column("email")]
        [StringLength(255)]
        [Comment("Email do contato")]
        public string? Email { get; set; }

        [Column("supplier_id")]
        [ForeignKey("supplier_id")]
        [Comment("Fornecedor associado ao contato")]
        public long SupplierId { get; set; }
        public virtual Supplier? Supplier { get; set; }
    }
}
