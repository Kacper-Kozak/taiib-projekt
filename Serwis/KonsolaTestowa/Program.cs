using BLL;
using DAL;
using Model;

namespace KonsolaTestowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new DbSerwis();

            var repoUzytkownik = new UzytkownikRepository(db);
            var serwisUzytkownik = new UzytkownicyWSerwisie(repoUzytkownik);

            Console.WriteLine("Użytkownicy posortowani alfabetycznie:");
            foreach (var u in serwisUzytkownik.PobierzPosortowanychUzytkownikow())
            {
                Console.WriteLine($"- {u.Nazwa} ({u.Rola})");
            }

            Console.WriteLine($"\n Liczba użytkowników: {serwisUzytkownik.PoliczUzytkownikow()}\n");

            var repoSprzet = new SprzetRepository(db);

            Console.WriteLine(" Lista sprzętów:");
            foreach (var s in repoSprzet.PobierzWszystkie())
            {
                Console.WriteLine($"- {s.Nazwa} ({s.Typ})");
            }

            Console.WriteLine("\n Test zakończony.");
        }
    }
}
