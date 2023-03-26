using Model;
using WebAPI.DTO;
using static Model.RunePage;

namespace WebAPI.Converter
{
    public static class RunePageConverter
    {
        public static RunePageDTO toDTO(this RunePage runePage)
            {
                return new RunePageDTO
                {
                    Name = runePage.Name,
                    Runes = runePage.Runes.ToDictionary(dico => dico.Key, dico => dico.Value.toDTO())
                };
            }

        public static RunePage toModel(this RunePageDTO runePageDTO)
        {
            RunePage runePage = new RunePage(runePageDTO.Name);

            foreach (KeyValuePair<Category, RuneDTO> dico in runePageDTO.Runes)
            {
                 runePage[dico.Key] = dico.Value.toModel();
            }
            return runePage;
         }
    }
    
}
