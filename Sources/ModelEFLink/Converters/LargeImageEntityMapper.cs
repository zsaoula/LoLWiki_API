using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink.Converters
{
    public static class LargeImageEntityMapper
    {
        public static LargeImageEntity toEntity(this LargeImage? image)
        {
            LargeImageEntity result = new LargeImageEntity()
            {
                Base64 = image?.Base64,
            };
            if(image.Id != 0)
            {
                result.Id = image.Id;
            }
            return result;
        }

        public static LargeImage toModel(this LargeImageEntity image)
        {
            LargeImage result = new LargeImage(image.Base64);
            result.Id = image.Id;
            return result;
        }
    }
}
