using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.Model.Enums
{
    /// <summary>
    /// Método de pagamento:<br />
    /// 1. Dinheiro<br />
    /// 2. PIX<br />
    /// 3. Cartão de Crédito<br />
    /// 4. Cartão de Débito<br />
    /// 5. Transferência Bancária<br />
    /// 6. Boleto<br />
    /// 7. Cheque<br />
    /// 99. Outros<br />
    /// </summary>
    public enum PaymentMethodEnum
    {
        [Comment("Dinheiro")]
        [Display(Name = "Dinheiro")]
        Cash = 1,

        [Comment("PIX")]
        [Display(Name = "PIX")]
        Pix = 2,

        [Comment("C. Crédito")]
        [Display(Name = "C. Crédito")]
        DebitCard = 3,

        [Comment("C. Débito")]
        [Display(Name = "C. Débito")]
        CreditCard = 4,

        [Comment("Transf. Bancária")]
        [Display(Name = "Transf. Bancária")]
        BankTransfer = 5,

        [Comment("Boleto")]
        [Display(Name = "Boleto")]
        BankSlip = 6,

        [Comment("Cheque")]
        [Display(Name = "Cheque")]
        Check = 7,

        [Comment("Outros")]
        [Display(Name = "Outros")]
        Other = 99
    }
}
