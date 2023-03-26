using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink.Converters
{
    public static class SkinEntityMapper
    {
        public static SkinEntity toEntity(this Skin skin)
        {
            return new SkinEntity()
            {
                Name = skin.Name,
                Description = skin.Description,
                Icon = skin.Icon,
                Price = skin.Price,
                Image = skin.Image.toEntity(),
                Champion = skin.Champion.toEntity()
            };
        }

        public static Skin toModel(this SkinEntity skin)
        {
            return new Skin(skin.Name, skin.Champion.toModel(), skin.Price, skin.Icon, skin.Image.Base64, skin.Description);

        }

        public static IEnumerable<Skin> toModels(this IEnumerable<SkinEntity?> skins)
        {
            return skins.Select(c => c.toModel());
        }

        public static IEnumerable<SkinEntity> toEntities(this IEnumerable<Skin?> skins)
        {
            if (skins == null)
            {
                return Enumerable.Empty<SkinEntity>();
            }
            return skins.Select(c => c.toEntity());
        }
    }
}
