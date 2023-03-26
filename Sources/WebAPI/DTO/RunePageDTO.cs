using static Model.RunePage;

namespace WebAPI.DTO
{
    public partial class RunePageDTO
    {
        public string Name { get; set; }
        public Dictionary<Category, RuneDTO> Runes { get; set; }

        public RunePageDTO()
        {
            Runes = new Dictionary<Category, RuneDTO>();
        }
    }
}
