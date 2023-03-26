using EntityFLib;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEFLink.Converters
{
    public static class SkillEntityMapper
    {
        public static SkillEntity toEntity(this Skill skill)
        {
            return new SkillEntity()
            {
                Name = skill.Name,
                Description = skill.Description,
                Type = skill.Type.ToString()
            };
        }

        public static Skill toModel(this SkillEntity skill)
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

        public static IEnumerable<Skill> toModels(this IEnumerable<SkillEntity?> skills)
        {
            return skills.Select(c => c.toModel());
        }

        public static IEnumerable<SkillEntity> toEntities(this IEnumerable<Skill?> skills)
        {
            return skills.Select(c => c.toEntity());
        }
    }
}
