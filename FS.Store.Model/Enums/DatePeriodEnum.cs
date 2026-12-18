using System.ComponentModel.DataAnnotations;

namespace FS.Store.Model.Enums
{
    public enum DatePeriodEnum
    {
        [Display(Name = "Personalizado")]
        Custom = 0,

        [Display(Name = "Mês atual")]
        CurrentMonth = 1,

        [Display(Name = "Mês anterior")]
        PreviousMonth = 2,

        [Display(Name = "Últimos 30 dias")]
        Last30Days = 3,

        [Display(Name = "Hoje")]
        Today = 4,

        [Display(Name = "Esta semana")]
        CurrentWeek = 5,

        [Display(Name = "Semana passada")]
        PreviousWeek = 6,

        [Display(Name = "Este ano")]
        CurrentYear = 7,

        [Display(Name = "Ano passado")]
        PreviousYear = 8,

        [Display(Name = "Todo o período")]
        AllTime = 9
    }
}
