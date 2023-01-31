using Microsoft.EntityFrameworkCore;

namespace UnitTestsInMemory
{
    public class ChampionsDBTests
    {
        [Fact]
        public void Add_Test()
        {
            var options = new DbContextOptionsBuilder<LoLContext>()
                .UseInMemoryDatabase(databaseName: "Add_Test_DB_Champions")
                .Options;

            using (var context = new LoLContext(options))
            {
                ChampionEntity jarod = new ChampionEntity { Name = "Jarod", Bio = "Sympa" };
                ChampionEntity bertrand = new ChampionEntity { Name = "Bertrand", Bio = "Rigolo" };
                ChampionEntity salo = new ChampionEntity { Name = "Salo", Bio = "Loufoque" };

                context.champions.Add(jarod);
                context.champions.Add(bertrand);
                context.champions.Add(salo);
                context.SaveChanges();
            }

            using (var context = new LoLContext(options))
            {
                Assert.Equal(3, context.champions.Count());
                Assert.Equal("Jarod", context.champions.First().Name);
            }

        }

        [Fact]
        public void Modify_Test()
        {
            var options = new DbContextOptionsBuilder<LoLContext>()
                .UseInMemoryDatabase(databaseName: "Modify_Test_DB_Champions")
                .Options;

            using (var context = new LoLContext(options))
            {
                ChampionEntity jarod = new ChampionEntity { Name = "Jarod", Bio = "Sympa" };
                ChampionEntity bertrand = new ChampionEntity { Name = "Bertrand", Bio = "Rigolo" };
                ChampionEntity salo = new ChampionEntity { Name = "Salo", Bio = "Loufoque" };

                context.champions.Add(jarod);
                context.champions.Add(bertrand);
                context.champions.Add(salo);
                context.SaveChanges();
            }

            using (var context = new LoLContext(options))
            {
                string nameToFind = "o";
                Assert.Equal(2, context.champions.Where(c => c.Name.ToLower().Contains(nameToFind)).Count());
                nameToFind = "lo";
                Assert.Equal(1, context.champions.Where(c => c.Name.ToLower().Contains(nameToFind)).Count());
                var lo = context.champions.Where(n => n.Name.ToLower().Contains(nameToFind)).First();
                lo.Name = "Choro";
                context.SaveChanges();
            }

            using (var context = new LoLContext(options))
            {
                string nameToFind = "ro";
                Assert.Equal(2, context.champions.Where(n => n.Name.ToLower().Contains(nameToFind)).Count());
                nameToFind = "e";
                Assert.Equal(1, context.champions.Where(n => n.Name.ToLower().Contains(nameToFind)).Count());
            }
        }
    }
}