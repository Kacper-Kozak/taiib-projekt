using IBLL;
using Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UzytkownicyController : ControllerBase
    {
        private readonly IUzytkownicyWSerwisie serwis;

        public UzytkownicyController(IUzytkownicyWSerwisie uzytkownicyWSerwisie)
        {
            serwis = uzytkownicyWSerwisie;
        }

        // GET: api/uzytkownicy
        [HttpGet]
        public ActionResult<IEnumerable<Uzytkownik>> GetWszyscy()
        {
            var uzytkownicy = serwis.PobierzPosortowanychUzytkownikow();
            return Ok(uzytkownicy);
        }

        // GET: api/uzytkownicy/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaUzytkownikow()
        {
            int liczba = serwis.PoliczUzytkownikow();
            return Ok(liczba);
        }
    }
}
