using EntityFLib;
using Model;
using ModelEFLink.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink
{
    public static class ChampionEntityMapper
    {
        public static ChampionEntity toEntity(this Champion champion)
        {
            ChampionEntity result = new ChampionEntity()
            {
                Name = champion.Name,
                Bio = champion.Bio,
                Class = champion.Class.ToString(), // si champion.Class est null, utilise une chaîne vide comme valeur par défaut
                Icon = champion.Icon,
                Image = champion.Image?.toEntity() ?? new LargeImageEntity(), // si champion.Image est null, retourne null comme valeur par défaut
                Skills = champion.Skills?.toEntities()?.ToList() ?? new List<SkillEntity>(), // si champion.Skills est null, retourne un HashSet vide comme valeur par défaut
                Skins = champion.Skins?.toEntities()?.ToList() ?? new List<SkinEntity>(), // si champion.Skins est null, retourne une List vide comme valeur par défaut
                Characteristics = champion.Characteristics?.toEntity().ToList() ?? new List<CharacteristicEntity>() // si champion.Characteristics est null, retourne un Dictionary vide comme valeur par défaut
            };
            if(champion.Id != 0)
            {
                result.Id = champion.Id;
                return result;
            }
            return result;
        }

        public static Champion toModel(this ChampionEntity champion)
        {
            bool championClass = Enum.TryParse<ChampionClass>(champion.Class, out ChampionClass rn);
            if (championClass == false)
            {
                Champion championRes = new Champion(champion.Name, ChampionClass.Unknown, champion.Icon, champion.Image.Base64, champion.Bio);
                championRes.Id = champion.Id;
                championRes = champion.Characteristics.toModel(championRes);

                foreach (SkillEntity i in champion.Skills)
                {
                    championRes.AddSkill(i.toModel());
                }
                foreach (SkinEntity i in champion.Skins)
                {
                    championRes.AddSkin(i.toModel());
                }
                return championRes;
            }
            else
            {
                Champion championRes = new Champion(champion.Name, (ChampionClass)Enum.Parse(typeof(ChampionClass), champion.Class), champion.Icon, champion.Image.Base64, champion.Bio);
                championRes.Id = champion.Id;
                championRes = champion.Characteristics.toModel(championRes);
                return championRes;
            }
        }

        public static IEnumerable<Champion> toModels(this IEnumerable<ChampionEntity?> champions)
        {
            return champions.Select(c => c.toModel());
        }

    }
}
