using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.Model.Enums
{
    /// <summary>
    /// Status de pagamento da nota, sendo:<br />
    /// 1. Aberto<br />
    /// 2. Parcialmente Pago<br />
    /// 3. Pago<br />
    /// </summary>
    public enum SupplierInvoiceStatusEnum
    {
        [Comment("Devendo")]
        [Display(Name = "Devendo")]
        Owe = -1,

        [Comment("Aberto")]
        [Display(Name = "Aberto")]
        Open = 1,

        [Comment("Parcialmente Pago")]
        [Display(Name = "Parcialmente Pago")]
        PartiallyPaid = 2,

        [Comment("Pago")]
        [Display(Name = "Pago")]
        Paid = 3
    }
}
