using Model;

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
                Champion = skin.Champion.toDTO()
            };
        }

        public static Skin toModel(this SkinDTO skin)
        {
            return new Skin(skin.Name, skin.Champion.toModel(), skin.Price, skin.Icon,skin.Image.Base64, skin.Description);

        }

        public static IEnumerable<Skin> toModels(this IEnumerable<SkinDTO?> skins)
        {
            return skins.Select(c => c.toModel());
        }

        public static IEnumerable<SkinDTO> toDTOs(this IEnumerable<Skin?> champions)
        {
            return champions.Select(c => c.toDTO());
        }
    }
}
