using FS.Store.Model.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class RegisterSuplierPaymentViewModel
    {
        [DisplayName("Fornecedor")]
        [Required(ErrorMessage = "Informe o fornecedor.")]
        public long SupplierId { get; set; }

        [DisplayName("Data")]
        [Required(ErrorMessage = "Informe a data do pagamento.")]
        public DateTime Date { get; set; } = DateTime.Today;

        [DisplayName("Valor Pago")]
        [Required(ErrorMessage = "Informe o valor pago ao fornecedor.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Informe um valor válido.")]
        public decimal Amount { get; set; }
        [DisplayName("Valor Total Devido")]
        public decimal TotalAmountDue { get; set; }

        [DisplayName("Observações")]
        [StringLength(255)]
        public string? Notes { get; set; }

        [DisplayName("Forma de Pagamento")]
        [Required(ErrorMessage = "Informe a forma de pagamento.")]
        public PaymentMethodEnum PaymentMethod { get; set; }


        public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
    }
}
