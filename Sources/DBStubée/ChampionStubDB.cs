using EntityFLib;
using Microsoft.EntityFrameworkCore;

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

            modelBuilder.Entity<ChampionEntity>().HasData(
                new ChampionEntity { Id= 1, Name = "Jarod", Bio = "Sympa" },
                new ChampionEntity { Id = 2, Name = "Bertrand", Bio = "Rigolo" },
                new ChampionEntity { Id = 3, Name = "Salo", Bio = "Loufoque" }
            );
        }
    }
}