using FS.Store.Model.Extensions;
using System.Linq.Dynamic.Core;

namespace FS.Store.DAL.Extensions
{
    public static class IQueryableExtensions
    {
        public static IQueryable<T> ApplySortingDynamic<T>(this IQueryable<T> query, Dictionary<string, string> ordering)
        {
            bool first = true;

            foreach (var param in ordering)
            {
                var property = param.Key;
                var direction = param.Value?.ToLowerInvariant();

                if (direction.IsNullOrEmpty())
                    continue;

                if (direction == "asc")
                {
                    query = first
                        ? query.OrderBy(property)
                        : ((IOrderedQueryable<T>)query).ThenBy(property);
                }
                else if (direction == "desc")
                {
                    query = first
                        ? query.OrderBy($"{property} descending")
                        : ((IOrderedQueryable<T>)query).ThenBy($"{property} descending");
                }

                first = false;
            }

            return query;
        }
    }
}
