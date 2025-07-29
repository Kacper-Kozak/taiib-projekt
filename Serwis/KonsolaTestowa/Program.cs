using BLL;
using DAL;
using Microsoft.Extensions.Configuration;
using Model;
namespace KonsolaTestowa
{
    internal class Program
    {
        static IConfiguration _configuration;
        Program(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        static async Task Main(string[] args)
        {
            using var db = new DbSerwis();

            var repoUzytkownik = new UzytkownikRepository(db);
            var serwisUzytkownik = new UzytkownicyService(repoUzytkownik, _configuration);
            Console.WriteLine("===== UŻYTKOWNICY =====");
            Console.WriteLine("Użytkownicy posortowani alfabetycznie:");
            foreach (var u in (await serwisUzytkownik.PobierzPosortowanychUzytkownikow()))
            {
                Console.WriteLine($"- {u.Nazwa} ({u.Rola})");
            }
            Console.WriteLine($"\nLiczba użytkowników: {serwisUzytkownik.PoliczUzytkownikow()}\n");

            Console.WriteLine("===== SPRZĘT =====");
            var repoSprzet = new SprzetRepository(db);
            var serwisSprzet = new SprzetService(repoSprzet);
            Console.WriteLine("Lista sprzętów:");
            foreach (var s in (await repoSprzet.PobierzWszystkie()))
            {
                Console.WriteLine($"- {s.Nazwa} ({s.Typ})");
                try
                {
                    var nrSeryjny = s.GetType().GetProperty("NrSeryjny")?.GetValue(s);
                    if (nrSeryjny != null)
                    {
                        Console.WriteLine($"  Nr Seryjny: {nrSeryjny}");
                    }
                }
                catch
                {

                }
            }

            Console.WriteLine($"\nLiczba sprzętów: {serwisSprzet.PoliczSprzety()}\n");

            Console.WriteLine("===== ZLECENIA =====");
            var repoZlecenie = new ZlecenieRepository(db);
            var serwisZlecenie = new ZleceniaService(repoZlecenie);

            Console.WriteLine("Lista wszystkich zleceń:");
            foreach (var z in (await serwisZlecenie.PobierzPosortowaneZlecenia()))
            {
                Console.WriteLine($"- Zlecenie #{z.ZlecenieId}: {(z.Opis?.Length > 0 ? z.Opis.Substring(0, Math.Min(50, z.Opis.Length)) + "..." : "(brak opisu)")} " +
                    $"[Status: {z.Status}]");
                Console.WriteLine($"  Zleceniodawca: {z.Zleceniodawca?.Nazwa ?? "(brak)"}, Wykonawca: {z.Wykonawca?.Nazwa ?? "(brak)"}");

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

            StatusZlecenia statusDoFiltrowania = StatusZlecenia.WTrakcie;
            Console.WriteLine($"Zlecenia o statusie '{statusDoFiltrowania}':");
            var zleceniaWgStatusu = (await serwisZlecenie.PobierzZleceniaWgStatusu(statusDoFiltrowania)).ToList();
            if (zleceniaWgStatusu.Any())
            {
                foreach (var z in zleceniaWgStatusu)
                {
                    Console.WriteLine($"- Zlecenie #{z.ZlecenieId}: {(z.Opis?.Length > 0 ? z.Opis.Substring(0, Math.Min(30, z.Opis.Length)) + "..." : "(brak opisu)")}");
                }
            }
            else
            {
                Console.WriteLine($"Brak zleceń o statusie '{statusDoFiltrowania}'");
            }

            var uzytkownicy = (await repoUzytkownik.PobierzWszystkich()).ToList();
            if (uzytkownicy.Count() != 0)
            {
                var przykladowyUzytkownik = uzytkownicy.First();
                Console.WriteLine($"\nZlecenia użytkownika '{przykladowyUzytkownik.Nazwa}' jako zleceniodawcy:");

                var zleceniaUzytkownika = (await serwisZlecenie.PobierzZleceniaUzytkownika(
                    przykladowyUzytkownik.UzytkownikId, true)).ToList();

                if (zleceniaUzytkownika.Any())
                {
                    foreach (var z in zleceniaUzytkownika)
                    {
                        Console.WriteLine($"- Zlecenie #{z.ZlecenieId}: {(z.Opis?.Length > 0 ? z.Opis.Substring(0, Math.Min(30, z.Opis.Length)) + "..." : "(brak opisu)")}");
                    }
                }
                else
                {
                    Console.WriteLine($"Użytkownik '{przykladowyUzytkownik.Nazwa}' nie ma zleceń jako zleceniodawca");
                }

                Console.WriteLine($"\nZlecenia użytkownika '{przykladowyUzytkownik.Nazwa}' jako wykonawcy:");
                zleceniaUzytkownika = (await serwisZlecenie.PobierzZleceniaUzytkownika(
                    przykladowyUzytkownik.UzytkownikId, false)).ToList();

                if (zleceniaUzytkownika.Any())
                {
                    foreach (var z in zleceniaUzytkownika)
                    {
                        Console.WriteLine($"- Zlecenie #{z.ZlecenieId}: {(z.Opis?.Length > 0 ? z.Opis.Substring(0, Math.Min(30, z.Opis.Length)) + "..." : "(brak opisu)")}");
                    }
                }
                else
                {
                    Console.WriteLine($"Użytkownik '{przykladowyUzytkownik.Nazwa}' nie ma zleceń jako wykonawca");
                }
            }

            Console.WriteLine("\n===== ZASOBY =====");
            var repoZasob = new ZasobRepository(db);
            var serwisZasob = new ZasobyService(repoZasob);

            Console.WriteLine("Lista wszystkich zasobów:");
            foreach (var z in (await serwisZasob.PobierzPosortowaneZasoby()))
            {
                Console.WriteLine($"- {z.Nazwa}: {z.Ilosc} szt.");
            }

            Console.WriteLine($"\nLiczba typów zasobów: {serwisZasob.PoliczZasoby()}");
            Console.WriteLine($"Sumaryczna ilość wszystkich zasobów: {serwisZasob.SumarycznaIloscZasobow()} szt.");

            int progStanu = 10;
            Console.WriteLine($"\nZasoby o stanie poniżej {progStanu} sztuk:");
            var zasobyNiskiStan = (await serwisZasob.PobierzZasobyPonizejStanu(progStanu)).ToList();
            if (zasobyNiskiStan.Any())
            {
                foreach (var z in zasobyNiskiStan)
                {
                    Console.WriteLine($"- {z.Nazwa}: {z.Ilosc} szt. (NISKI STAN!)");
                }
            }
            else
            {
                Console.WriteLine($"Brak zasobów o stanie poniżej {progStanu} sztuk");
            }

            Console.WriteLine("\n===== ZAMÓWIENIA =====");
            var repoZamowienie = new ZamowienieRepository(db);
            var serwisZamowienie = new ZamowieniaService(repoZamowienie);

            Console.WriteLine("Lista wszystkich zamówień:");
            foreach (var z in (await serwisZamowienie.PobierzPosortowaneZamowienia()))
            {
                Console.WriteLine($"- Zamówienie #{z.ZamowienieId} z dnia {z.Data.ToShortDateString()}");

                if (z.PowiazaneZasoby != null && z.PowiazaneZasoby.Any())
                {
                    Console.WriteLine("  Zamówione zasoby:");
                    foreach (var pz in z.PowiazaneZasoby)
                    {
                        if (pz.Zasob != null)
                            Console.WriteLine($"- {pz.Zasob.Nazwa}: {pz.Ilosc} szt.");
                        else
                            Console.WriteLine($"- Zasób ID {pz.ZasobId}: {pz.Ilosc} szt. (brak załadowanej nazwy)");
                    }
                }
                else
                {
                    Console.WriteLine("  Brak zamówionych zasobów");
                }
            }

            Console.WriteLine($"\nLiczba zamówień: {serwisZamowienie.PoliczZamowienia()}");

            DateTime doDaty = DateTime.Now;
            Console.WriteLine($"\nZamówienia z ostatniego miesiąca ({doDaty}):");
            var zamowieniaZOkresu = (await serwisZamowienie.PobierzZamowieniaSortPoDacieMal(doDaty)).ToList();
            if (zamowieniaZOkresu.Any())
            {
                foreach (var z in zamowieniaZOkresu)
                {
                    Console.WriteLine($"- Zamówienie #{z.ZamowienieId} z dnia {z.Data.ToShortDateString()}");
                }
            }
            else
            {
                Console.WriteLine("Brak zamówień z tego okresu");
            }

            
            Console.WriteLine("\n===== WIADOMOŚCI =====");
            var repoWiadomosc = new WiadomoscRepository(db);
            var serwisWiadomosc = new WiadomosciService(repoWiadomosc);

            Console.WriteLine("Lista wszystkich wiadomości:");
            foreach (var w in (await serwisWiadomosc.PobierzWszystkieWiadomosci()))
            {
                Console.WriteLine($"- Wiadomość #{w.WiadomoscId} z {w.DataWyslania}");
                Console.WriteLine($"  Od: {w.Nadawca?.Nazwa ?? "(brak)"} Do: {w.Adresat?.Nazwa ?? "(brak)"}");
                Console.WriteLine($"  Zlecenie: #{w.ZlecenieId}");
                Console.WriteLine($"  Treść: {(w.Tresc?.Length > 0 ? w.Tresc.Substring(0, Math.Min(50, w.Tresc.Length)) + "..." : "(brak treści)")}");
            }

            Console.WriteLine($"\nLiczba wiadomości: {serwisWiadomosc.PoliczWiadomosci()}");

            if (uzytkownicy.Count != 0)
            {
                var przykladowyUzytkownik = uzytkownicy.First();
                Console.WriteLine($"\nWiadomości wysłane przez użytkownika '{przykladowyUzytkownik.Nazwa}':");

                var wiadomosciWyslane = (await serwisWiadomosc.PobierzWiadomosciPoNadawcy(przykladowyUzytkownik.UzytkownikId)).ToList();
                if (wiadomosciWyslane.Any())
                {
                    foreach (var w in wiadomosciWyslane)
                    {
                        Console.WriteLine($"- Do: {w.Adresat?.Nazwa ?? "(brak)"}, Data: {w.DataWyslania}");
                        Console.WriteLine($"  Treść: {(w.Tresc?.Length > 0 ? w.Tresc.Substring(0, Math.Min(30, w.Tresc.Length)) + "..." : "(brak treści)")}");
                    }
                }
                else
                {
                    Console.WriteLine($"Użytkownik '{przykladowyUzytkownik.Nazwa}' nie wysłał żadnych wiadomości");
                }

                Console.WriteLine($"\nWiadomości otrzymane przez użytkownika '{przykladowyUzytkownik.Nazwa}':");
                var wiadomosciOtrzymane = (await serwisWiadomosc.PobierzWiadomosciPoAdresacie(przykladowyUzytkownik.UzytkownikId)).ToList();
                if (wiadomosciOtrzymane.Any())
                {
                    foreach (var w in wiadomosciOtrzymane)
                    {
                        Console.WriteLine($"- Od: {w.Nadawca?.Nazwa ?? "(brak)"}, Data: {w.DataWyslania}");
                        Console.WriteLine($"  Treść: {(w.Tresc?.Length > 0 ? w.Tresc.Substring(0, Math.Min(30, w.Tresc.Length)) + "..." : "(brak treści)")}");
                    }
                }
                else
                {
                    Console.WriteLine($"Użytkownik '{przykladowyUzytkownik.Nazwa}' nie otrzymał żadnych wiadomości");
                }
            }

            if ((await repoZlecenie.PobierzWszystkie()).Any())
            {
                var przykladoweZlecenie = (await repoZlecenie.PobierzWszystkie()).First();
                Console.WriteLine($"\nWiadomości dotyczące zlecenia #{przykladoweZlecenie.ZlecenieId}:");

                var wiadomosciZlecenia = (await serwisWiadomosc.PobierzWiadomosciPoZleceniu(przykladoweZlecenie.ZlecenieId)).ToList();
                if (wiadomosciZlecenia.Any())
                {
                    foreach (var w in wiadomosciZlecenia)
                    {
                        Console.WriteLine($"- Od: {w.Nadawca?.Nazwa ?? "(brak)"} Do: {w.Adresat?.Nazwa ?? "(brak)"}, Data: {w.DataWyslania}");
                        Console.WriteLine($"  Treść: {(w.Tresc?.Length > 0 ? w.Tresc.Substring(0, Math.Min(30, w.Tresc.Length)) + "..." : "(brak treści)")}");
                    }
                }
                else
                {
                    Console.WriteLine($"Brak wiadomości dotyczących zlecenia #{przykladoweZlecenie.ZlecenieId}");
                }
            }

            if (uzytkownicy.Count >= 2 && (await repoZlecenie.PobierzWszystkie()).Any())
            {
                var nadawca = uzytkownicy.First();
                var adresat = uzytkownicy.Skip(1).First();
                var zlecenie = (await repoZlecenie.PobierzWszystkie()).First();

                Console.WriteLine($"\nWysyłanie testowej wiadomości od {nadawca.Nazwa} do {adresat.Nazwa} dotyczącej zlecenia #{zlecenie.ZlecenieId}...");
                
                await serwisWiadomosc.WyslijWiadomosc(
                    nadawca.UzytkownikId,
                    adresat.UzytkownikId,
                    zlecenie.ZlecenieId,
                    "To jest testowa wiadomość wysłana z programu konsoli."
                );
                
                Console.WriteLine("Wiadomość wysłana pomyślnie!");
            }
            

            Console.WriteLine("\n===== TEST ZAKOŃCZONY =====");
        }
    }
}