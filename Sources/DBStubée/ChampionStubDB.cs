using EntityFLib;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DBStubée
{
    public class ChampionStubDB : LoLContext
    {
        public ChampionStubDB()
        { }

        public ChampionStubDB(DbContextOptions<LoLContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var image = new[]
            {
                new LargeImageEntity {Id=1, Base64="base64img1"},
                new LargeImageEntity {Id=2, Base64="base64img2"},
                new LargeImageEntity {Id=3, Base64="base64img3"}
            };


            var skills = new[]
            {
            new SkillEntity { Id = 1, Name = "Claw", Description = "Attack with claws", Type = "Physical" },
            new SkillEntity { Id = 2, Name = "Leap", Description = "Jump to an enemy", Type = "Physical" },
            new SkillEntity { Id = 3, Name = "Sandstorm", Description = "Create a sandstorm", Type = "Magical" },
            new SkillEntity { Id = 4, Name = "Sleepy Trouble Bubble", Description = "Put an enemy to sleep", Type = "Magical" },
            new SkillEntity { Id = 5, Name = "Paddle Star", Description = "Shoot a star", Type = "Magical" },
        };

          

            var characteristics = new[]
            {
                new CharacteristicEntity { Id = 1, Key = "Fort", Value = 4},
                new CharacteristicEntity { Id = 1, Key = "Rapide", Value = 9},
                new CharacteristicEntity { Id = 1, Key = "Puissant", Value = 6},
                new CharacteristicEntity { Id = 4, Key = "Endurant", Value = 7},
                new CharacteristicEntity { Id = 5, Key = "Intelligent", Value = 8},
                new CharacteristicEntity { Id = 6, Key = "Furtif", Value = 5},


        };

            var champions = new[]
        {
            new ChampionEntity { Id = 1, Name = "Jarod", Bio = "Cool", Icon = "icon1", Class = "Assassin", Characteristics={ characteristics[0], characteristics[3] }, Image=image[0], Skills={ skills[1], skills[3] }  },
            new ChampionEntity { Id = 2, Name = "Susan", Bio = "Super", Icon = "icon2", Class = "Fighter", Characteristics={ characteristics[1], characteristics[4] }, Image=image[1], Skills={ skills[2], skills[4] } },
            new ChampionEntity { Id = 3, Name = "Zoe", Bio = "Sympa", Icon = "icon3", Class = "Mage", Characteristics={ characteristics[5], characteristics[2] }, Image=image[2], Skills={ skills[5], skills[3] } },
        };

      var skins = new[]
                {
                new SkinEntity { Id = 1, Name = "Classic Jarod", Description = "Classic Jarod skin", Icon = "icon4", Price = 975, Champion = champions[0], Image = new LargeImageEntity { Id = 1, Base64 = "base64img" } },
                new SkinEntity { Id = 2, Name = "Astronaut Jarod", Description = "Astronaut Jarod skin", Icon = "icon5", Price = 1350, Champion = champions[0], Image = new LargeImageEntity { Id = 2, Base64 = "base64img" } },
                new SkinEntity { Id = 3, Name = "Classic Susan", Description = "Classic Susan skin", Icon = "icon6", Price = 975, Champion = champions[1], Image = new LargeImageEntity { Id = 3, Base64 = "base64img" } },
                new SkinEntity { Id = 4, Name = "Pool Party Susan", Description = "Pool Party Susan skin", Icon = "icon7", Price = 1350, Champion = champions[1], Image = new LargeImageEntity { Id = 4, Base64 = "base64img" } },
                new SkinEntity { Id = 5, Name = "Classic Zoe", Description = "Classic Zoe skin", Icon = "icon8", Price = 975, Champion = champions[2], Image = new LargeImageEntity { Id = 5, Base64 = "base64img" } },
                new SkinEntity { Id = 6, Name = "Cyber Pop Zoe", Description = "Cyber Pop Zoe skin", Icon = "icon9", Price = 1350, Champion = champions[2], Image = new LargeImageEntity { Id = 6, Base64 = "base64img" } },
            };

            champions[0].Skins = new List<SkinEntity> { skins[0], skins[1] };
            champions[0].Skins = new List<SkinEntity> { skins[2], skins[3] };
            champions[0].Skins = new List<SkinEntity> { skins[3], skins[5] };



            modelBuilder.Entity<ChampionEntity>().HasData(
               champions
            );
        }
    }
}

//Unknown,
//Assassin,
//Fighter,
//Mage,
//Marksman,
//Support,
//Tank,

//Unknown,
//Basic,
//Passive,
//Ultimate