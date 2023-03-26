using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink
{
    public class DBDataManager : IDataManager
    {
        public IChampionsManager ChampionsMgr => new DBChampionManager();

        public ISkinsManager SkinsMgr => new DBSkinManager();

        public IRunesManager RunesMgr => throw new NotImplementedException();

        public IRunePagesManager RunePagesMgr => throw new NotImplementedException();
    }
}
