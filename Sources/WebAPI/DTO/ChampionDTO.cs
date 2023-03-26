namespace WebAPI.DTO
{
    public class ChampionDTO
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public string Icon { get; set; }
        public string Class { get; set; }
        public LargeImageDTO? Image { get; set; }
        public Dictionary<string, int>? Characteristics { get; set; }
        public List<SkinDTO>? Skins { get; set; }
        public HashSet<SkillDTO>? Skills { get; set; }

        public ChampionDTO()
        {
            Characteristics = new Dictionary<string, int>();
            Skins = new List<SkinDTO>();
            Skills = new HashSet<SkillDTO>();
        }
    }
}
