using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.Core.Service
{
    public class SupplierPaymentAllocationService(ISupplierPaymentAllocationRepository repository) : BaseService<SupplierPaymentAllocation, long>(repository), ISupplierPaymentAllocationService
    {
    }
}
