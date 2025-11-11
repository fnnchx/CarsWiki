using CarsWiki.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarsWiki.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<Character> Characters { get; set; }
        public DbSet<Appearance> Appearances { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<CharacterAppearance> CharacterAppearances { get; set; }
        public DbSet<LocationAppearance> LocationAppearances { get; set; }
        public DbSet<CharacterLocation> CharacterLocations { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CharacterAppearance>()
                .HasKey(ca => new { ca.CharacterId, ca.AppearanceId });

            modelBuilder.Entity<CharacterAppearance>()
                .HasOne(ca => ca.Character)
                .WithMany(c => c.CharacterAppearances)
                .HasForeignKey(ca => ca.CharacterId);

            modelBuilder.Entity<CharacterAppearance>()
                .HasOne(ca => ca.Appearance)
                .WithMany(a => a.CharacterAppearances)
                .HasForeignKey(ca => ca.AppearanceId); 
            modelBuilder.Entity<LocationAppearance>()
                .HasKey(la => new { la.LocationId, la.AppearanceId });

            modelBuilder.Entity<LocationAppearance>()
                .HasOne(la => la.Location)
                .WithMany(l => l.LocationAppearances)
                .HasForeignKey(la => la.LocationId);

            modelBuilder.Entity<LocationAppearance>()
                .HasOne(la => la.Appearance)
                .WithMany(a => a.LocationAppearances)
                .HasForeignKey(la => la.AppearanceId);
            modelBuilder.Entity<CharacterLocation>()
                .HasKey(ca => new { ca.CharacterId, ca.LocationId });

            modelBuilder.Entity<CharacterLocation>()
                .HasOne(ca => ca.Character)
                .WithMany(c => c.CharacterLocations)
                .HasForeignKey(ca => ca.CharacterId);

            modelBuilder.Entity<CharacterLocation>()
                .HasOne(ca => ca.Location)
                .WithMany(a => a.CharacterLocations)
                .HasForeignKey(ca => ca.LocationId);
        }
    }
}
