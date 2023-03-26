using Model;
using WebAPI.DTO;

namespace WebAPI.Converter
{
    public static class SkillConverter
    {
        public static SkillDTO toDTO(this Skill skill)
        {
            return new SkillDTO()
            {
                Name = skill.Name,
                Description = skill.Description,
                Type = skill.Type.ToString()
            };
        }

        public static Skill toModel(this SkillDTO skill)
        {
            bool skillClass = Enum.TryParse<SkillType>(skill.Type, out SkillType st);
            if (skillClass == false)
            {
                return new Skill(skill.Name, SkillType.Unknown, skill.Description);
            }
            else
            {
                return new Skill(skill.Name, (SkillType)Enum.Parse(typeof(SkillType), skill.Type), skill.Description);
            }
        }

        public static IEnumerable<Skill> toModels(this IEnumerable<SkillDTO?> skills)
        {
            return skills.Select(c => c.toModel());
        }

        public static IEnumerable<SkillDTO> toDTOs(this IEnumerable<Skill?> skills)
        {
            return skills.Select(c => c.toDTO());
        }
    }
}
