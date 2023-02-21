using EntityFLib;
using Model;
using static ModelEFLink.DBDataManager;

namespace ModelEFLink
{
    public class DBDataManager : IChampionsManager
    {
        private readonly LoLContext context;

        public DBDataManager(LoLContext context)
        {
            this.context = context;
        }

        async public Task<int> GetNbItems() => context.champions.Count();

        async public Task<int> GetNbItemsByCharacteristic(string charName) => context.champions.Where(c => c.Name.Equals(charName)).Count();

        async public Task<Champion> AddItem(Champion item)
        {
            context.champions.Add(item.toEntity());
            return  item;
        }

        public Task<IEnumerable<Champion>> GetItems(int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetNbItemsByName(string substring)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Champion>> GetItemsByName(string substring, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        public Task<Champion> UpdateItem(Champion oldItem, Champion newItem)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteItem(Champion item)
        {
            throw new NotImplementedException();
        }


        async public Task<IEnumerable<Champion?>> GetItemsByCharacteristic(string charName, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        async public Task<int> GetNbItemsByClass(ChampionClass championClass)
        {
            throw new NotImplementedException();
        }

        async public Task<IEnumerable<Champion?>> GetItemsByClass(ChampionClass championClass, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        async public Task<int> GetNbItemsBySkill(Skill? skill)
        {
            throw new NotImplementedException();
        }

        async public Task<IEnumerable<Champion?>> GetItemsBySkill(Skill? skill, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetNbItemsByRunePage(RunePage? runePage)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Champion?>> GetItemsByRunePage(RunePage? runePage, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetNbItemsBySkill(string skill)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Champion?>> GetItemsBySkill(string skill, int index, int count, string? orderingPropertyName = null, bool descending = false)
        {
            throw new NotImplementedException();
        }

        //public Task<int> GetNbItems()
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<IEnumerable<Champion?>> GetItems(int index, int count, string? orderingPropertyName = null, bool descending = false)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<int> GetNbItemsByName(string substring)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<IEnumerable<Champion?>> GetItemsByName(string substring, int index, int count, string? orderingPropertyName = null, bool descending = false)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<Champion?> UpdateItem(Champion? oldItem, Champion? newItem)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<Champion?> AddItem(Champion? item)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<bool> DeleteItem(Champion? item)
        //{
        //    throw new NotImplementedException();
        //}
    }
}