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
        public DbSet<SkillEntity> skills { get; set; }
        public DbSet<CharacteristicEntity> characteristics { get; set; }
        public DbSet<LargeImageEntity> largeimages { get; set; }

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
            //définition de la clé primaire de Champion
            modelBuilder.Entity<ChampionEntity>().HasKey(c => c.Id);
            modelBuilder.Entity<ChampionEntity>().Property(n => n.Id).ValueGeneratedOnAdd();

            //définition de la clé primaire de Characteristic
            modelBuilder.Entity<CharacteristicEntity>().HasKey(c => c.Id);
            //définition du mode de génération de la clé : génération à l'insertion
            modelBuilder.Entity<CharacteristicEntity>().Property(c => c.Id).ValueGeneratedOnAdd();

            //définition de la clé primaire de LargeImage
            modelBuilder.Entity<LargeImageEntity>().HasKey(c => c.Id);
            modelBuilder.Entity<LargeImageEntity>().Property(c => c.Id).ValueGeneratedOnAdd();

            //définition de la clé primaire de LargeImage
            modelBuilder.Entity<SkillEntity>().HasKey(c => c.Id);
            modelBuilder.Entity<SkillEntity>().Property(c => c.Id).ValueGeneratedOnAdd();

            //définition de la clé primaire de Skin
            modelBuilder.Entity<SkinEntity>().HasKey(c => c.Id);
            modelBuilder.Entity<SkinEntity>().Property(c => c.Id).ValueGeneratedOnAdd();

            modelBuilder.Entity<SkinEntity>().Property<int>("ChampionForeignKey");

            modelBuilder.Entity<SkinEntity>()
            .HasOne(m => m.Champion)
            .WithMany(a => a.Skins)
            .HasForeignKey("ChampionForeignKey")
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SkinEntity>().HasOne(m => m.Image).WithMany().OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<ChampionEntity>().HasOne(m => m.Image).WithMany().OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ChampionEntity>().HasMany(m => m.Skills);
            modelBuilder.Entity<ChampionEntity>().HasMany(m => m.Characteristics);



            base.OnModelCreating(modelBuilder);
        }



    }
}
