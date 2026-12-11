using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FS.Store.Model.Entity
{
    /// <summary>
    /// Entidade para registrar o valor total vendido pelos vendedores
    /// </summary>
    [Comment("Registra o valor total vendido pelos vendedores")]
    [Table("seller_total_sales")]
    public class SellerTotalSales : BaseEntity<long>
    {
        /// <summary>
        /// Data em que o vendedor realizou as vendas
        /// </summary>
        [Column("date", TypeName = "date")]
        [Comment("Data das vendas")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        /// <summary>
        /// Valor total das vendas do vendedor
        /// </summary>
        [Column("amount", TypeName = "decimal(18,2)")]
        [Comment("Valor total das vendas")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        /// <summary>
        /// Observações
        /// </summary>
        [Column("notes")]
        [Comment("Observações")]
        [StringLength(255)]
        public string? Notes { get; set; }

        /// <summary>
        /// ID do vendedor
        /// </summary>
        [Column("seller_id")]
        [ForeignKey("seller_id")]
        [Comment("Vendedor")]
        public Guid SellerId { get; set; }
        public virtual User? Seller { get; set; }

        /// <summary>
        /// ID da operação
        /// </summary>
        [Column("operation_id")]
        [ForeignKey("operation_id")]
        [Comment("ID da Operação")]
        public Guid OperationId { get; set; }
        public virtual Operation? Operation { get; set; }
    }
}
