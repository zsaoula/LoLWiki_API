using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace UnitTestsSQLiteInMemory
{
    public class ChampionsDBTests
    {
        [Fact]
        public void Add_Test()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<LoLContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new LoLContext(options))
            {
                context.Database.EnsureCreated();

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
                context.Database.EnsureCreated();

                Assert.Equal(3, context.champions.Count());
                Assert.Equal("Jarod", context.champions.First().Name);
            }

        }

        [Fact]
        public void Modify_Test()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<LoLContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new LoLContext(options))
            {
                context.Database.EnsureCreated();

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
                context.Database.EnsureCreated();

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
                context.Database.EnsureCreated();

                string nameToFind = "ro";
                Assert.Equal(2, context.champions.Where(n => n.Name.ToLower().Contains(nameToFind)).Count());
                nameToFind = "e";
                Assert.Equal(1, context.champions.Where(n => n.Name.ToLower().Contains(nameToFind)).Count());
            }
        }
    }
}