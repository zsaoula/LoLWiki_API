using Model;
using WebAPI.DTO;

namespace WebAPI.Converter
{
    public static class SkinConverter
    {
        public static SkinDTO toDTO(this Skin skin)
        {
            return new SkinDTO()
            {
                Name = skin.Name,
                Description = skin.Description,
                Icon = skin.Icon,
                Price = skin.Price,
                Image = skin.Image.toDTO(),
                //Champion = skin.Champion.toDTO()
            };
        }

        public static Skin toModel(this SkinDTO skin, Champion championSkin)
        {
            return new Skin(skin.Name, championSkin, skin.Price, skin.Icon,skin.Image.Base64, skin.Description);

        }

        public static IEnumerable<Skin> toModels(this IEnumerable<SkinDTO?> skins,Champion championSkin)
        {
            return skins.Select(c => c.toModel(championSkin));
        }

        public static IEnumerable<SkinDTO> toDTOs(this IEnumerable<Skin?> skins)
        {
            if(skins == null) {
                return Enumerable.Empty<SkinDTO>();
            }
            return skins.Select(c => c.toDTO());
        }
    }
}
