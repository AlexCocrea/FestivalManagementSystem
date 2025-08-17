using Microsoft.EntityFrameworkCore;
using FestivalApp.Models;

namespace FestivalApp.Data
{
    public class FestivalContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Festival> Festivaluri { get; set; }
        public DbSet<Eveniment> Evenimente { get; set; }
        public DbSet<Bilet> Bilete { get; set; }
        public DbSet<Rezervare> Rezervari { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=FestivaluriDB;user=root;password=1234",
                new MySqlServerVersion(new Version(8, 0, 33))
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).HasColumnName("id");
                entity.Property(u => u.Nume).HasColumnName("nume");
                entity.Property(u => u.Prenume).HasColumnName("prenume");
                entity.Property(u => u.Email).HasColumnName("email");
                entity.Property(u => u.Parola).HasColumnName("parola");
                entity.Property(u => u.Tip).HasColumnName("tip");

                entity.HasMany(u => u.EvenimenteArtist)
                      .WithOne(e => e.Artist)
                      .HasForeignKey(e => e.ArtistId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.Bilete)
                      .WithOne(b => b.User)
                      .HasForeignKey(b => b.UserId);

                entity.HasMany(u => u.Rezervari)
                      .WithOne(r => r.User)
                      .HasForeignKey(r => r.UserId);
            });

            modelBuilder.Entity<Festival>(entity =>
            {
                entity.ToTable("Festivaluri");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).HasColumnName("id");
                entity.Property(f => f.Nume).HasColumnName("nume");
                entity.Property(f => f.Locatie).HasColumnName("locatie");
                entity.Property(f => f.DataInceput).HasColumnName("data_inceput");
                entity.Property(f => f.DataSfarsit).HasColumnName("data_sfarsit");

                entity.HasMany(f => f.Evenimente)
                      .WithOne(e => e.Festival)
                      .HasForeignKey(e => e.FestivalId);

                entity.HasMany(f => f.Bilete)
                      .WithOne(b => b.Festival)
                      .HasForeignKey(b => b.FestivalId);
            });

            modelBuilder.Entity<Eveniment>(entity =>
            {
                entity.ToTable("Evenimente");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nume).HasColumnName("nume");
                entity.Property(e => e.Descriere).HasColumnName("descriere");
                entity.Property(e => e.Data).HasColumnName("data");
                entity.Property(e => e.Ora).HasColumnName("ora");
                entity.Property(e => e.FestivalId).HasColumnName("festival_id");
                entity.Property(e => e.ArtistId).HasColumnName("artist_id");

                entity.HasMany(e => e.Rezervari)
                      .WithOne(r => r.Eveniment)
                      .HasForeignKey(r => r.EvenimentId);
            });

            modelBuilder.Entity<Bilet>(entity =>
            {
                entity.ToTable("Bilete");
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Id).HasColumnName("id");
                entity.Property(b => b.UserId).HasColumnName("user_id");
                entity.Property(b => b.FestivalId).HasColumnName("festival_id");
                entity.Property(b => b.Categorie).HasColumnName("categorie");
                entity.Property(b => b.Pret).HasColumnName("pret");

                entity.HasOne(b => b.User)
                      .WithMany(u => u.Bilete)
                      .HasForeignKey(b => b.UserId);

                entity.HasOne(b => b.Festival)
                      .WithMany(f => f.Bilete)
                      .HasForeignKey(b => b.FestivalId);
            });

            modelBuilder.Entity<Rezervare>(entity =>
            {
                entity.ToTable("Rezervari");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).HasColumnName("id");
                entity.Property(r => r.UserId).HasColumnName("user_id");
                entity.Property(r => r.EvenimentId).HasColumnName("eveniment_id");
                entity.Property(r => r.Status).HasColumnName("status");

                entity.HasOne(r => r.User)
                      .WithMany(u => u.Rezervari)
                      .HasForeignKey(r => r.UserId);

                entity.HasOne(r => r.Eveniment)
                      .WithMany(e => e.Rezervari)
                      .HasForeignKey(r => r.EvenimentId);
            });
        }
    }
}
