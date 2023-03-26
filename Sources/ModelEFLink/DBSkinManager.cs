using EntityFLib;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Model;
using ModelEFLink.Converters;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink
{
    public class DBSkinManager : ISkinsManager
    {
        private readonly LoLContext context = new LoLContext();

        private static Func<SkinEntity, ChampionEntity?, bool> filterByChampion = (skin, champion) => champion != null && skin.Champion.Equals(champion!);

        private static Func<SkinEntity, string, bool> filterByName = (skin, substring) => skin.Name.Contains(substring, StringComparison.InvariantCultureIgnoreCase);

        async public Task<Skin?> AddItem(Skin? item)
        {
            using (LoLContext context = new LoLContext())
            {
                if (await context.skins.Where(c => c.Name == item.Name).CountAsync() == 0 && context.champions.Contains(item.Champion.toEntity()))
                {
                    var newItem = await context.skins.AddItemGeneral(item?.toEntity());
                    await context.SaveChangesAsync();
                    return newItem?.toModel();
                }
                return null;
            }
        }

        async public Task<bool> DeleteItem(Skin? item)
        {
            using (LoLContext context = new LoLContext())
            {
                if (item.Name.IsNullOrEmpty())
                {
                    return false;
                }
                var list = await GetItemsByName(item.Name, 0, 1);
                if (list.Count() != 0)
                {
                    bool result = await context.skins.DeleteItemGeneral(list.First().toEntity());
                    await context.SaveChangesAsync();
                    return result;
                }
                return false;
            }
        }

        async public Task<IEnumerable<Skin?>> GetItems(int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.skins.GetItemsWithFilterAndOrdering(
                    skin => true,
                    index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<IEnumerable<Skin?>> GetItemsByChampion(Champion? champion, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.skins.GetItemsWithFilterAndOrdering(
                    skin => filterByChampion(skin, champion?.toEntity()),
                    index, count, orderingPropertyName, descending);

            return result.toModels();
        }

        async public Task<IEnumerable<Skin?>> GetItemsByName(string substring, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.skins.GetItemsWithFilterAndOrdering(
                    skin => filterByName(skin, substring),
                    index, count, orderingPropertyName, descending);

            return result.toModels();
        }

        async public Task<int> GetNbItems()
        => await context.skins.GetNbItemsWithFilter(
                    skin => true);

        async public Task<int> GetNbItemsByChampion(Champion? champion)
         => await context.skins.GetNbItemsWithFilter(
                    skin => filterByChampion(skin, champion?.toEntity()));

        async public Task<int> GetNbItemsByName(string substring)
        => await context.skins.GetNbItemsWithFilter(
                    skin => filterByName(skin, substring));

        async public Task<Skin?> UpdateItem(Skin? oldItem, Skin? newItem)
        {
            using (LoLContext context = new LoLContext())
            {
                if (oldItem.Name.IsNullOrEmpty())
                {
                    return null;
                }
                var old = await GetItemsByName(oldItem.Name, 0, 1);
                if (old.Count() != 0 && await context.skins.Where(c => c.Name == oldItem.Name).CountAsync() == 0)
                {
                    var result = await context.skins.UpdateItemGeneral(old?.First().toEntity(), newItem?.toEntity());
                    await context.SaveChangesAsync();
                    return result?.toModel();
                }
                return null;
            }
        }
    }
}
