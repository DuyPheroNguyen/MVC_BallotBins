using BallotBinMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace BallotBinMVC.Data
{
    public class BallotBinContext : DbContext
    {
        public BallotBinContext(DbContextOptions<BallotBinContext> options)
            : base(options)
        {
        }

        public DbSet<TableUser> Users { get; set; }
        public DbSet<TableAfvaldetectie> afvaldetectie { get; set; }
        public DbSet<TableFollow> Follows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // table_users
            modelBuilder.Entity<TableUser>(entity =>
            {
                entity.ToTable("table_users", "dbo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").HasColumnType("nchar(10)");
                entity.Property(e => e.Username).HasColumnName("username").HasColumnType("text");
                entity.Property(e => e.Role).HasColumnName("role").HasColumnType("text");
            });

            // table_afvaldetectie
            // table_afvaldetectie
            modelBuilder.Entity<TableAfvaldetectie>(entity =>
            {
                entity.ToTable("table_afvaldetectie", "dbo");
                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id")
                    .HasColumnType("nchar(10)");

                entity.Property(e => e.naam)
                    .HasColumnName("naam")
                    .HasColumnType("text");

                entity.Property(e => e.tijd)
                    .HasColumnName("tijd")
                    .HasColumnType("datetime");

                entity.Property(e => e.stelling)
                    .HasColumnName("stelling")
                    .HasColumnType("text");

                entity.Property(e => e.antwoord_A)
                    .HasColumnName("antwoord_A")
                    .HasColumnType("text");

                entity.Property(e => e.antwoord_B)
                    .HasColumnName("antwoord_B")
                    .HasColumnType("text");

                entity.Property(e => e.stemmen_voor)
                    .HasColumnName("stemmen_voor")
                    .HasColumnType("int");

                entity.Property(e => e.stemmen_tegen)
                    .HasColumnName("stemmen_tegen")
                    .HasColumnType("int");

                entity.Property(e => e.afvalteller)
                    .HasColumnName("afval_teller")
                    .HasColumnType("int");

                entity.Property(e => e.capaciteit)
                    .HasColumnName("capaciteit")
                    .HasColumnType("int");

                entity.Property(e => e.prullenbak_status)
                    .HasColumnName("prullenbak_status")
                    .HasColumnType("varchar(50)");

                entity.Property(e => e.kaart)
                    .HasColumnName("kaart")
                    .HasColumnType("varchar(MAX)");
            });

            // table_follows
            modelBuilder.Entity<TableFollow>(entity =>
            {
                entity.ToTable("table_follows", "dbo");
                entity.HasKey(e => new { e.FollowingUserId, e.FollowedUserId });

                entity.Property(e => e.FollowingUserId)
                    .HasColumnName("following_user_id")
                    .HasColumnType("nchar(10)");

                entity.Property(e => e.FollowedUserId)
                    .HasColumnName("followed_user_id")
                    .HasColumnType("nchar(10)");
            });
        }
    }
}