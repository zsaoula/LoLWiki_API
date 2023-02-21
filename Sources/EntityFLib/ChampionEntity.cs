namespace EntityFLib
{
    public class ChampionEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Bio { get; set; }
        public ICollection<SkinEntity> Skins { get; set; } = new List<SkinEntity>();

    }
}