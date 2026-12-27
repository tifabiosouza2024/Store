using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.Core.Service
{
    public class SupplierPaymentService(ISupplierPaymentRepository repository) : BaseService<SupplierPayment, long>(repository), ISupplierPaymentService
    {
    }
}
