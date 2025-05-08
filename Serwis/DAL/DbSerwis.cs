using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Model;
using System.Drawing;

namespace DAL
{
    public class DbSerwis : DbContext
    {

        public DbSet<Uzytkownik> Uzytkownicy { get; set; }
        public DbSet<Sprzet> Sprzety { get; set; }
        public DbSet<Zasob> Zasoby { get; set; }
        public DbSet<Zamowienie> Zamowienia { get; set; }
        public DbSet<Zlecenie> Zlecenia { get; set; }
        public DbSet<Wiadomosc> Wiadomosci { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Talib;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"); 
        }


        public DbSerwis(DbContextOptions<DbSerwis> options) : base(options)
        {}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Zlecenie>()
                .HasOne(z => z.Zleceniodawca)
                .WithMany(u => u.ZleceniaZleceniodawcy)
                .HasForeignKey(z => z.ZleceniodawcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Zlecenie>()
                .HasOne(z => z.Wykonawca)
                .WithMany(u => u.ZleceniaWykonawcy)
                .HasForeignKey(z => z.WykonawcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ZamowienieZasob>()
                .HasKey(zz => new { zz.ZamowienieId, zz.ZasobId });

            modelBuilder.Entity<ZamowienieZasob>()
                .HasOne(zz => zz.Zamowienie)
                .WithMany(zamowienie => zamowienie.PowiazaneZasoby)
                .HasForeignKey(zz => zz.ZamowienieId);

            modelBuilder.Entity<ZamowienieZasob>()
                .HasOne(zz => zz.Zasob)
                .WithMany(zasob => zasob.PowiazaneZamowienia)
                .HasForeignKey(zz => zz.ZasobId);

            modelBuilder.Entity<Wiadomosc>()
                .HasOne(w => w.Nadawca)
                .WithMany()
                .HasForeignKey(w => w.NadawcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Wiadomosc>()
                .HasOne(w => w.Adresat)
                .WithMany()
                .HasForeignKey(w => w.AdresatId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);


        }
    }
}
