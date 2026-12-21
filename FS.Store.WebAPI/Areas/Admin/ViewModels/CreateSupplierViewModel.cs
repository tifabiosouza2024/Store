using FS.Store.Model.Enums;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class CreateSupplierViewModel
    {
        public long Id { get; set; }

        [Display(Name = "Tipo de pessoa")]
        [Required(ErrorMessage = "Selecione o tipo de pessoa.")]
        public PersonTypeEnum PersonType { get; set; }

        [Display(Name = "Razão social")]
        [StringLength(255)]
        public string? LegalName { get; set; }

        [Display(Name = "Nome")]
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(255)]
        public string TradeName { get; set; } = null!;

        [Display(Name = "CPF/CNPJ")]
        [StringLength(20)]
        public string? TaxId { get; set; }

        [Display(Name = "Telefone")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [Display(Name = "E-mail")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(255)]
        public string? Email { get; set; }
    }
}
