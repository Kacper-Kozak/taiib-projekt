    using Model;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace IBLL
    {
        public interface IZamowieniaService
        {
            Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia();
            Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data);
            Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data);
            Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data);
            Task<Zamowienie?> PobierzZamowieniePoId(int id);
            Task<int> PoliczZamowienia();
            Task Dodaj(Zamowienie zamowienie);
            Task Usun(int id);
            Task Aktualizuj(Zamowienie zamowienie);
        }
    }
