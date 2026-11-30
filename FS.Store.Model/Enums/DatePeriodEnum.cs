using System.ComponentModel.DataAnnotations;

namespace FS.Store.Model.Enums
{
    public enum DatePeriodEnum
    {
        [Display(Name = "Mês atual")]
        CurrentMonth = 1,

        [Display(Name = "Mês anterior")]
        PreviousMonth = 2,

        [Display(Name = "Hoje")]
        Today = 3,

        [Display(Name = "Esta semana")]
        CurrentWeek = 4,

        [Display(Name = "Semana passada")]
        PreviousWeek = 5,

        [Display(Name = "Este ano")]
        CurrentYear = 6,

        [Display(Name = "Ano passado")]
        PreviousYear = 7,

        [Display(Name = "Todo o período")]
        AllTime = 8
    }
}
