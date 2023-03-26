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
        //internal static IEnumerable<T?> GetItemsWithFilterAndOrdering<T>(this IEnumerable<T> collection, Func<T, bool> filter, int index, int count, string? orderingPropertyName = null, bool descending = false)
        //{
        //    IEnumerable<T> temp = collection;
        //    temp = temp.Where(item => filter(item));
        //    if (orderingPropertyName != null)
        //    {
        //        var prop = typeof(T).GetProperty(orderingPropertyName!);
        //        if (prop != null)
        //        {
        //            collection = descending ? collection.OrderByDescending(item => prop.GetValue(item))
        //                                : collection.OrderBy(item => prop.GetValue(item));
        //        }
        //    }
        //    return collection.Skip(index * count).Take(count);
        //}

        internal static Task<IEnumerable<T?>> GetItemsWithFilterAndOrdering<T>(this IEnumerable<T> collection,
            Func<T, bool> filter, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            IEnumerable<T> temp = collection;
            temp = temp.Where(item => filter(item));
            if (orderingPropertyName != null)
            {
                var prop = typeof(T).GetProperty(orderingPropertyName!);
                if (prop != null)
                {
                    temp = descending ? temp.OrderByDescending(item => prop.GetValue(item))
                                        : temp.OrderBy(item => prop.GetValue(item));
                }
            }
            return Task.FromResult<IEnumerable<T?>>(temp.Skip(index * count).Take(count));
        }

        internal static Task<int> GetNbItemsWithFilter<T>(this IEnumerable<T> collection, Func<T, bool> filter)
        {
            return Task.FromResult(collection.Count(item => filter(item)));
        }

        //internal static T AddItemGeneral<T>(this DbSet<T> collection, T item) where T : class
        //{
        //    if (item == null)
        //    {
        //        return default(T);
        //    }
        //    collection.Add(item);
        //    return item;
        //}

        internal static Task<T?> AddItemGeneral<T>(this DbSet<T> collection, T? item) where T : class
        {
            if (item == null)
            {
                return Task.FromResult<T?>(default(T));
            }
            collection.Add(item);
            return Task.FromResult<T?>(item);
        }

        //internal static T UpdateItemGeneral<T>(this DbSet<T> collection, T oldItem, T newItem) where T : class
        //{
        //    if (oldItem == null || newItem == null) return default(T);

        //    if (!collection.Contains(oldItem))
        //    {
        //        return default(T);
        //    }
        //    collection.Remove(oldItem!);
        //    collection.Add(newItem!);
        //    return newItem;
        //}

        internal static Task<T?> UpdateItemGeneral<T>(this DbSet<T> collection, T? oldItem, T? newItem) where T : class
        {
            if (oldItem == null || newItem == null) return Task.FromResult<T?>(default(T));

            //if (!collection.Contains(oldItem))
            //{
            //    return Task.FromResult<T?>(default(T));
            //}

            collection.Remove(oldItem!);
            collection.Add(newItem!);
            return Task.FromResult<T?>(newItem);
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
