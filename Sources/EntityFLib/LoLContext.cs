using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFLib
{
    public class LoLContext : DbContext
    {
        public DbSet<ChampionEntity> champions { get; set; }

         public LoLContext()
         { }

          public LoLContext(DbContextOptions<LoLContext> options)
           : base(options)
                { }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LoLBDD.mdf;Trusted_Connection=True;");
            }
            
        }

        

    }
}
