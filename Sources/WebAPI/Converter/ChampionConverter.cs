using Model;

namespace WebAPI.Converter
{
    public static class ChampionConverter
    {
        public static ChampionDTO toDTO(this Champion champion)
        {
            return new ChampionDTO()
            {
                Name = champion.Name,
                Bio = champion.Bio,
                Class = champion.Class.ToString(),
                Icon = champion.Icon,
                Image = champion.Image.toDTO(),
                Skills = champion.Skills.toDTOs().ToHashSet(),
                Skins = champion.Skins.toDTOs().ToList(),
                Characteristics = champion.Characteristics.ToDictionary(dico => dico.Key, dico => dico.Value)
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
                    championRes.AddSkin(i.toModel());
                }
                return championRes;
            }
            else
            {
                Champion championRes = new Champion(champion.Name, (ChampionClass)Enum.Parse(typeof(ChampionClass), champion.Class),champion.Icon, champion.Image.Base64, champion.Bio);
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
