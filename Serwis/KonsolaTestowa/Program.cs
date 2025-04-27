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
                Console.WriteLine($"NR Seryjny:  {s.NrSeryjny}");
            }

            var repoZlecenie = new ZlecenieRepository(db);
            var serwisZlecenie = new ZarzadzanieZleceniami(repoZlecenie);
            Console.WriteLine("Lista wszystkich zleceń:");
            foreach (var z in serwisZlecenie.PobierzWszystkiePosortowane())
            {
                Console.WriteLine($"- Zlecenie #{z.ZlecenieId}: {z.Opis.Substring(0, Math.Min(50, z.Opis.Length))}... " +
                    $"[Status: {z.Status}]");
                Console.WriteLine($"  Zleceniodawca: {z.Zleceniodawca?.Nazwa}, Wykonawca: {z.Wykonawca?.Nazwa}");

                if (z.Sprzety != null && z.Sprzety.Any())
                {
                    Console.WriteLine("  Przypisany sprzęt:");
                    foreach (var s in z.Sprzety)
                    {
                        Console.WriteLine($"  - {s.Nazwa} ({s.Typ})");
                    }
                }
            }
            Console.WriteLine($"\nLiczba zleceń: {serwisZlecenie.PoliczZlecenia()}\n");



            var repoZamowienie = new ZamowienieRepository(db);
            var serwisZamowienie = new ZarzadzanieZamowieniami(repoZamowienie);
            Console.WriteLine("Lista wszystkich Zamówień:");
            foreach (var z in serwisZamowienie.PobierzWszystkiePosortowane())
            {
                Console.WriteLine($"- Zamowienie #{z.ZamowienieId}: {z.Data}");

                if (z.Zasoby != null && z.Zasoby.Any())
                {

                }
            }
            Console.WriteLine($"\nLiczba zamowień: {serwisZamowienie.PoliczZamowienia()}\n");




            Console.WriteLine("\n Test zakończony.");
        }
    }
}
