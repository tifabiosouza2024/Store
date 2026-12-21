using FS.Store.Model.Entity;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SupplierListViewModel
    {
        public IEnumerable<Supplier> Suppliers { get; set; } = [];
    }
}
