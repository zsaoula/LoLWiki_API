using Model;
using WebAPI.DTO;

namespace WebAPI.Converter
{
    public static class LargeImageConverter
    {
        public static LargeImageDTO toDTO(this LargeImage? image)
        {
            return new LargeImageDTO()
            {
                Base64 = image?.Base64,
            };
        }

        public static LargeImage toModel(this LargeImageDTO image)
        {
            return new LargeImage(image.Base64);
        }

    }
}
