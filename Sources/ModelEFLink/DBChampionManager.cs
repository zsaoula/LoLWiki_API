using EntityFLib;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Model;
using ModelEFLink.Converters;
using System.Data.SqlTypes;
using static ModelEFLink.DBChampionManager;

namespace ModelEFLink
{
    //IDataManager
    public class DBChampionManager : IChampionsManager
    {
        private readonly LoLContext context = new LoLContext();

        public DBChampionManager()
        {
        }

        private Func<ChampionEntity, string, bool> filterByCharacteristic = (champ, charName) =>
        {
            foreach (CharacteristicEntity charac in champ.Characteristics)
            {
                if(charac.Key == charName)
                {
                    return true;
                }   
            }
            return false;
        };

        private Func<ChampionEntity, ChampionClass, bool> filterByClass = (champ, championClass) =>
        {
            if(Enum.TryParse<ChampionClass>(champ.Class, out ChampionClass rn) == false)
            {
                return false;
            }
            return (ChampionClass)Enum.Parse(typeof(ChampionClass), champ.Class) == championClass;
        };


        //private Func<ChampionEntity, ChampionClass, bool> filterByClass = (champ, championClass) => champ.Class == championClass;
        private Func<ChampionEntity, SkillEntity?, bool> filterBySkill = (champ, skill) => skill != null && champ.Skills.Contains(skill!);
        private static Func<ChampionEntity, string, bool> filterBySkillSubstring = (champ, skill) => champ.Skills.Any(s => s.Name.Contains(skill, StringComparison.InvariantCultureIgnoreCase));
        private Func<ChampionEntity, string, bool> filterByName = (champ, substring) => champ.Name.Contains(substring, StringComparison.InvariantCultureIgnoreCase);

        async public Task<int> GetNbItems() => await context.champions.CountAsync();

        async public Task<int> GetNbItemsByCharacteristic(string charName) 
            => await context.champions.GetNbItemsWithFilter(champ => filterByCharacteristic(champ, charName));

        async public Task<Champion?> AddItem(Champion? item)
        {
            using(LoLContext context = new LoLContext())
            {
                if (context.champions.Where(c => c.Name == item.Name).Count() == 0)
                {
                    var newItem = await context.champions.AddItemGeneral(item?.toEntity());
                    await context.SaveChangesAsync();
                    return newItem?.toModel();
                }
                return null;  
            }
        }

        async public Task<IEnumerable<Champion?>> GetItems(int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(c => true, index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<int> GetNbItemsByName(string substring)
        => await context.champions.GetNbItemsWithFilter(champ => filterByName(champ, substring));

        async public Task<IEnumerable<Champion?>> GetItemsByName(string substring, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(
                        champ => filterByName(champ, substring),
                        index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<Champion?> UpdateItem(Champion? oldItem, Champion? newItem)
        {
            using (LoLContext context = new LoLContext())
            {
                if(oldItem.Name.IsNullOrEmpty())
                {
                    return null;
                }
                var list = await GetItemsByName(oldItem.Name, 0, 1);
                if (list.Count() != 0)
                {
                    var result = await context.champions.UpdateItemGeneral(list.First().toEntity(), newItem?.toEntity());
                    await context.SaveChangesAsync();
                    return result?.toModel();
                }
                return null;
            }
            
        }

        async public Task<bool> DeleteItem(Champion? item)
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
                    bool result = await context.champions.DeleteItemGeneral(list.First().toEntity());
                    await context.SaveChangesAsync();
                    return result;
                }
                return false;
            }
        }


        async public Task<IEnumerable<Champion?>> GetItemsByCharacteristic(string charName, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(
                        champ => filterByCharacteristic(champ, charName),
                        index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<int> GetNbItemsByClass(ChampionClass championClass)
        => await context.champions.GetNbItemsWithFilter(champ => filterByClass(champ, championClass));

        async public Task<IEnumerable<Champion?>> GetItemsByClass(ChampionClass championClass, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(
                        champ => filterByClass(champ, championClass),
                        index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<int> GetNbItemsBySkill(Skill? skill)
        => await context.champions.GetNbItemsWithFilter(champ => filterBySkill(champ, skill?.toEntity()));

        async public Task<IEnumerable<Champion?>> GetItemsBySkill(Skill? skill, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(
                        champ => filterBySkill(champ, skill?.toEntity()),
                        index, count, orderingPropertyName, descending);
            return result.toModels();
        }


        async public Task<int> GetNbItemsBySkill(string skill)
           => await context.champions.GetNbItemsWithFilter(champ => filterBySkillSubstring(champ, skill));


        async public Task<IEnumerable<Champion?>> GetItemsBySkill(string skill, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            var result = await context.champions.GetItemsWithFilterAndOrdering(
                        champ => filterBySkillSubstring(champ, skill),
                        index, count, orderingPropertyName, descending);
            return result.toModels();
        }

        async public Task<int> GetNbItemsByRunePage(RunePage? runePage)
        {
            throw new NotImplementedException();
        }

        async public Task<IEnumerable<Champion?>> GetItemsByRunePage(RunePage? runePage, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

    }
}