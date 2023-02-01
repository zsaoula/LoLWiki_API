using DBStubée;
using EntityFLib;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace UnitTestsSQLiteInMemoryStub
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

            using (var context = new ChampionStubDB(options))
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


            using (var context = new ChampionStubDB(options))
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

            using (var context = new ChampionStubDB(options))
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