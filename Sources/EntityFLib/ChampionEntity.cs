namespace EntityFLib
{
    public class ChampionEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public string Icon { get; set; }
        public string Class { get; set; }
        public LargeImageEntity Image { get; set; } = new LargeImageEntity();
        public ICollection<CharacteristicEntity> Characteristics { get; set; } = new List<CharacteristicEntity>();
        public ICollection<SkinEntity> Skins { get; set; } = new List<SkinEntity>();
        public ICollection<SkillEntity> Skills { get; set; } = new List<SkillEntity>();

    }
}