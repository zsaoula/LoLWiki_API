using Model;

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
            };
        }

        public static Rune toModel(this RuneDTO rune)
        {
            bool runeFam = Enum.TryParse<RuneFamily>(rune.RuneFamily, out RuneFamily rn);
            //RuneFamily runeFam = (RuneFamily)Enum.Parse(typeof(RuneFamily), rune.RuneFamily);
            if(runeFam == false)
            {
                return new Rune(rune.Name, RuneFamily.Unknown,"","", rune.Description);
            }
            return new Rune(rune.Name, (RuneFamily)Enum.Parse(typeof(RuneFamily), rune.RuneFamily),"","", rune.Description);
        }
    }
}
