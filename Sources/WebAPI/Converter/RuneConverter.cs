using Model;
using WebAPI.DTO;

namespace WebAPI.Converter
{
    public static class RuneConverter
    {
        public static RuneDTO toDTO(this Rune rune)
        {
            return new RuneDTO()
            {
                Name = rune.Name,
                Description = rune.Description,
                RuneFamily = rune.Family.ToString(),
                Icon = rune.Icon,
                Image = rune.Image.toDTO()
            };
        }

        public static Rune toModel(this RuneDTO rune)
        {
            bool runeFam = Enum.TryParse<RuneFamily>(rune.RuneFamily, out RuneFamily rn);
            //RuneFamily runeFam = (RuneFamily)Enum.Parse(typeof(RuneFamily), rune.RuneFamily);
            if(runeFam == false)
            {
                return new Rune(rune.Name, RuneFamily.Unknown,rune.Icon,rune.Image.Base64, rune.Description);
            }
            return new Rune(rune.Name, (RuneFamily)Enum.Parse(typeof(RuneFamily), rune.RuneFamily),"","", rune.Description);
        }
    }
}
