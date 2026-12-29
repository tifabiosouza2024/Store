using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SupplierInvoiceCreateViewModel
    {
        [Display(Name = "Fornecedor")]
        [Required(ErrorMessage = "Selecione um fornecedor.")]
        public long? SupplierId { get; set; }

        [Display(Name = "Número da nota/pedido")]
        [Required(ErrorMessage = "Informe o número da nota/pedido.")]
        public long? InvoiceNumber { get; set; } = null!;

        [DisplayName("Observações")]
        [StringLength(255)]
        public string? Notes { get; set; }

        [Display(Name = "Data de emissão")]
        [Required(ErrorMessage = "Informe a data de emissão.")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "Valor total")]
        [Required(ErrorMessage = "Informe o valor total.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Amount { get; set; }

        public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
    }
}
