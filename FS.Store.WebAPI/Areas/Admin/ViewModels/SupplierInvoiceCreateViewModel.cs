using Microsoft.AspNetCore.Mvc.Rendering;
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
        [StringLength(50, ErrorMessage = "O número deve ter no máximo 50 caracteres.")]
        public string InvoiceNumber { get; set; } = null!;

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
