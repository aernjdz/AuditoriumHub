using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace AuditoriumHub.DataAccess.Memory.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Sala> Sale => Set<Sala>();
    public DbSet<Budynek> Budynki => Set<Budynek>();
    public DbSet<Rezerwacja> Rezerwacje => Set<Rezerwacja>();
    public DbSet<HistoriaRezerwacji> HistoriaRezerwacji => Set<HistoriaRezerwacji>();
    public DbSet<Uzytkownik> Uzytkownicy => Set<Uzytkownik>();
    public DbSet<Wyposazenie> Wyposazenia => Set<Wyposazenie>();
    public DbSet<WyposazenieSali> WyposazenieSali => Set<WyposazenieSali>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Budynek>()
            .HasMany(b => b.Sale)
            .WithOne(s => s.Budynek)
            .HasForeignKey(s => s.BudynekId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sala>()
            .HasMany(s => s.Rezerwacje)
            .WithOne(r => r.Sala)
            .HasForeignKey(r => r.SalaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WyposazenieSali>()
            .HasOne(w => w.Sala)
            .WithMany(s => s.WyposazenieSal)
            .HasForeignKey(w => w.SalaId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WyposazenieSali>()
            .HasOne(w => w.Wyposazenie)
            .WithMany(w => w.WyposazenieSal)
            .HasForeignKey(w => w.WyposazenieId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<WyposazenieSali>()
            .HasIndex(w => new { w.SalaId, w.WyposazenieId })
            .IsUnique();

        modelBuilder.Entity<Uzytkownik>()
            .HasDiscriminator<string>("Rola")
            .HasValue<Administrator>(nameof(Administrator))
            .HasValue<Prowadzacy>(nameof(Prowadzacy));
        modelBuilder.Entity<Uzytkownik>()
            .HasIndex(u => u.Email)
            .IsUnique();
        modelBuilder.Entity<Uzytkownik>()
            .Property(u => u.PasswordHash)
            .HasMaxLength(200);

        modelBuilder.Entity<Rezerwacja>()
            .HasOne<Uzytkownik>()
            .WithMany()
            .HasForeignKey(r => r.UzytkownikId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<HistoriaRezerwacji>()
            .HasOne(h => h.Rezerwacja)
            .WithMany()
            .HasForeignKey(h => h.RezerwacjaId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<HistoriaRezerwacji>()
            .HasOne<Uzytkownik>()
            .WithMany()
            .HasForeignKey(h => h.UzytkownikId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
