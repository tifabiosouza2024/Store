using System.ComponentModel.DataAnnotations;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SellerTotalSalesViewModel
    {
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Informe o valor das vendas.")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Informe um valor válido.")]
        public decimal Amount { get; set; }

        [StringLength(255)]
        public string? Notes { get; set; }

    }
}
