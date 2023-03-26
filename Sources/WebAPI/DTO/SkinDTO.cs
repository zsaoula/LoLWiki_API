namespace WebAPI.DTO
{
    public class SkinDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public float Price { get; set; }
        public string Icon { get; set; }
        public LargeImageDTO Image { get; set; }
        //public ChampionDTO Champion { get; set; }
    }
}
