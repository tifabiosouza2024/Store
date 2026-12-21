using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SupplierContactCreateViewModel
    {
        [Required(ErrorMessage = "Informe o nome do contato.")]
        [StringLength(255)]
        [Display(Name = "Nome")]
        public string Name { get; set; } = null!;

        [StringLength(20)]
        [Display(Name = "Telefone")]
        public string? Phone { get; set; }

        [StringLength(255)]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Selecione um fornecedor.")]
        [Display(Name = "Fornecedor")]
        public long? SupplierId { get; set; }

        public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
    }
}
