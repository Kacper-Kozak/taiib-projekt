using BLL;
using DAL;

namespace KonsolaTestowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new DbSerwis();
            var repo = new UzytkownikRepository(db);

            foreach(var u in repo.GetUzytkownicy())
            {
                Console.WriteLine(u.Nazwa);
            }

            var us = new UzytkownicyWSerwisie(repo);

            foreach(var u in us.PobierzPosortowanychUrzytkonikow())
            {
                Console.WriteLine(u.Nazwa);
            }

            Console.WriteLine(us.PoliczUzytkowników());
        }
    }
}
