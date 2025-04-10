using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class DbSerwis : DbContext
    {

        public DbSet<Uzytkownik> Uzytkownicy { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SerwisKomp2;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
    }
}
