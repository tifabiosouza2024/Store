using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FS.Store.Model.Enums
{
    public enum PersonTypeEnum
    {
        [Comment("Pessoa Física")]
        [Display(Name = "Pessoa Física")]
        Individual = 1,

        [Comment("Pessoa Jurídica")]
        [Display(Name = "Pessoa Jurídica")]
        LegalEntity = 2
    }
}
