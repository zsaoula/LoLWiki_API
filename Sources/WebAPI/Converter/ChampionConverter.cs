using Model;
using WebAPI.DTO;

namespace WebAPI.Converter
{
    public static class ChampionConverter
    {
        public static ChampionDTO toDTO(this Champion champion)
        {
            return new ChampionDTO()
            {
                Name = champion.Name ?? "", // si champion.Name est null, utilise une chaîne vide comme valeur par défaut
                Bio = champion.Bio ?? "",
                Class = champion.Class.ToString(), // si champion.Class est null, utilise une chaîne vide comme valeur par défaut
                Icon = champion.Icon,
                Image = champion.Image?.toDTO(), // si champion.Image est null, retourne null comme valeur par défaut
                Skills = champion.Skills?.toDTOs()?.ToHashSet() ?? new HashSet<SkillDTO>(), // si champion.Skills est null, retourne un HashSet vide comme valeur par défaut
                Skins = champion.Skins?.toDTOs()?.ToList() ?? new List<SkinDTO>(), // si champion.Skins est null, retourne une List vide comme valeur par défaut
                Characteristics = champion.Characteristics?.ToDictionary(dico => dico.Key, dico => dico.Value) ?? new Dictionary<string, int>() // si champion.Characteristics est null, retourne un Dictionary vide comme valeur par défaut
            };
        }

        public static Champion toModel(this ChampionDTO champion)
        {
            bool championClass = Enum.TryParse<ChampionClass>(champion.Class, out ChampionClass rn);
            if (championClass == false)
            {
                Champion championRes = new Champion(champion.Name, ChampionClass.Unknown,champion.Icon, champion.Image.Base64, champion.Bio);
                //répéte de code, function à faire
                
                foreach (KeyValuePair<string, int> dico in champion.Characteristics)
                    {
                        championRes.AddCharacteristics(new Tuple<string, int>(dico.Key, dico.Value));
                    }

                foreach (SkillDTO i in champion.Skills)
                {
                    championRes.AddSkill(i.toModel());
                }

                foreach (SkinDTO i in champion.Skins)
                {
                    championRes.AddSkin(i.toModel(championRes));
                }
                return championRes;
            }
            else
            {
                Champion championRes = new Champion(champion.Name, (ChampionClass)Enum.Parse(typeof(ChampionClass), champion.Class),champion.Icon, champion.Image.Base64, champion.Bio);
                //championRes.Id = champion.Id;
                foreach (KeyValuePair<string, int> dico in champion.Characteristics)
                {
                    championRes.AddCharacteristics(new Tuple<string, int>(dico.Key, dico.Value));
                }
                return championRes;
            }
            
            
        }

        public static IEnumerable<Champion> toModels(this IEnumerable<ChampionDTO?> champions)
        {
            return champions.Select(c => c.toModel());
        }

        public static IEnumerable<ChampionDTO> toDTOs(this IEnumerable<Champion?> champions)
        {
            return champions.Select(c => c.toDTO());
        }
    }
}
