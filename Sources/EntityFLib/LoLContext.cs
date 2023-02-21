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
        public DbSet<SkinEntity> skins { get; set; }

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //définition de la clé primaire de Nounours
            modelBuilder.Entity<ChampionEntity>().HasKey(c => c.Id);
            //définition du mode de génération de la clé : génération à l'insertion
            modelBuilder.Entity<ChampionEntity>().Property(n => n.Id).ValueGeneratedOnAdd();

            //définition de la clé primaire de Cylon
            modelBuilder.Entity<SkinEntity>().HasKey(c => c.Id);
            //définition du mode de génération de la clé : génération gérée par l'utilisateur (jamais par la base)
            modelBuilder.Entity<SkinEntity>().Property(c => c.Id).ValueGeneratedNever();

            modelBuilder.Entity<SkinEntity>().Property<int>("ChampionForeignKey");

            modelBuilder.Entity<SkinEntity>()
            .HasOne(m => m.Champion)
            .WithMany(a => a.Skins)
            .HasForeignKey("ChampionForeignKey");

            base.OnModelCreating(modelBuilder);
        }



    }
}
