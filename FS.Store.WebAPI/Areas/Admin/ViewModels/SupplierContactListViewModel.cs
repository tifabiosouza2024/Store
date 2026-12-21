using FS.Store.Model.Entity;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SupplierContactListViewModel
    {
        public long SupplierId { get; set; }

        public string SupplierName { get; set; } = null!;

        public IEnumerable<SupplierContact> Contacts { get; set; } = [];
    }
}
