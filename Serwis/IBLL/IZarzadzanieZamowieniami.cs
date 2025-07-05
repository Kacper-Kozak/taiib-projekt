    using Model;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace IBLL
    {
        public interface IZarzadzanieZamowieniami
        {
            IEnumerable<Zamowienie> PobierzPosortowaneZamowienia();
            IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data);
            IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data);
            IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data);
            Zamowienie PobierzZamowieniePoId(int id);
            int PoliczZamowienia();
            void Dodaj(Zamowienie zamowienie);
            void Usun(int id);
            void Aktualizuj(Zamowienie zamowienie);
        }
    }
