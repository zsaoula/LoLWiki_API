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
            };
        }
    }
}
