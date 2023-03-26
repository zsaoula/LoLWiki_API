using DBStubée;
using EntityFLib;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Model;
using ModelEFLink;

namespace TestDBDataManagerChampion
{
    public class DBDataChampion
    {
        //[Fact]
        //public async void AddChampion()
        //{
        //    var connection = new SqliteConnection("DataSource=:memory:");
        //    connection.Open();

        //    var options = new DbContextOptionsBuilder<LoLContext>()
        //        .UseSqlite(connection)
        //        .Options;

        //    Champion test = new Champion("Test", "Bio");
            //DBChampionManager context = new DBChampionManager(new ChampionStubDB(options));
            //using (var context = new ChampionStubDB(options))
            //{
            //    context.Database.EnsureCreated();

            //    / DBChampionManager context = new DBChampionManager(new ChampionStubDB(options));

            //    Assert.Equal(3, context.champions.Count());
            //    Assert.Equal("Jarod", context.champions.First().Name);
            //}

            //await context.AddItem(test);
            //Assert.Equal(1, await context.GetNbItemsByName("Test"));
                
        //}
    }
}