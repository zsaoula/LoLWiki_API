using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink
{
    static class ExtensionsDB
    {
        internal static IEnumerable<T?> GetItemsWithFilterAndOrdering<T>(this IEnumerable<T> collection, Func<T, bool> filter, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            IEnumerable<T> temp = collection;
            temp = temp.Where(item => filter(item));
            if (orderingPropertyName != null)
            {
                var prop = typeof(T).GetProperty(orderingPropertyName!);
                if (prop != null)
                {
                    collection = descending ? collection.OrderByDescending(item => prop.GetValue(item))
                                        : collection.OrderBy(item => prop.GetValue(item));
                }
            }
            return collection.Skip(index * count).Take(count);
        }

        internal static Task<int> GetNbItemsWithFilter<T>(this IEnumerable<T> collection, Func<T, bool> filter)
        {
            return Task.FromResult(collection.Count(item => filter(item)));
        }

        internal static T AddItemGeneral<T>(this DbSet<T> collection, T item) where T : class
        {
            if (item == null || collection.Contains(item))
            {
                return default(T);
            }
            collection.Add(item);
            return item;
        }

        internal static T UpdateItemGeneral<T>(this DbSet<T> collection, T oldItem, T newItem) where T : class
        {
            if (oldItem == null || newItem == null) return default(T);

            if (!collection.Contains(oldItem))
            {
                return default(T);
            }
            collection.Remove(oldItem!);
            collection.Add(newItem!);
            return newItem;
        }

        internal static Task<bool> DeleteItemGeneral<T>(this DbSet<T> collection, T? item) where T : class
        {
            if (item == null)
            {
                return Task.FromResult(false);
            }
            collection.Remove(item!);
            if (!collection.Contains(item))
            {
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
