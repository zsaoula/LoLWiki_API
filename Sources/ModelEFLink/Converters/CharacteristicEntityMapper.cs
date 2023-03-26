using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink.Converters
{
    public static class CharacteristicEntityMapper
    {
        public static IEnumerable<CharacteristicEntity> toEntity(this IDictionary<string,int> charac)
        {
            List<CharacteristicEntity> entities = new List<CharacteristicEntity>();
            foreach (KeyValuePair<string, int> dico in charac)
            {
                entities.Add(new CharacteristicEntity() { Key = dico.Key, Value = dico.Value });
            }

            return entities;
        }

        public static Champion toModel(this IEnumerable<CharacteristicEntity> charac, Champion champion)
        {
            Dictionary<string, int> dico = new Dictionary<string, int>();
            foreach(CharacteristicEntity entity in charac)
            {
                champion.AddCharacteristics(new Tuple<string, int>(entity.Key, entity.Value));
            }
            return champion;

        }

    }
}
