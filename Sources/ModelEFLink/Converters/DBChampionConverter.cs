using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink
{
    public static class ChampionEConverter
    {
        public static ChampionEntity toEntity(this Champion champion)
        {
            return new ChampionEntity()
            {
                Name = champion.Name,
                Bio = champion.Bio,
            };
        }

        public static Champion toModel(this ChampionEntity champion)
        {
            return new Champion(champion.Name, champion.Bio);
        }

        public static IEnumerable<Champion> toModels(this IEnumerable<ChampionEntity?> champions)
        {
            return champions.Select(c => c.toModel());
        }

    }
}
