using IBLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZleceniaController : ControllerBase
    {
        private readonly IZarzadzanieZleceniami serwis;

        public ZleceniaController(IZarzadzanieZleceniami zarzadzanieZleceniami)
        {
            serwis = zarzadzanieZleceniami;
        }

        // GET: api/zlecenia
        [HttpGet]
        public ActionResult<IEnumerable<Zlecenie>> GetWszystkie()
        {
            var zlecenia = serwis.PobierzWszystkiePosortowane();
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaZlecen()
        {
            var liczba = serwis.PoliczZlecenia();
            return Ok(liczba);
        }

        // GET: api/zlecenia/status?status=Nowe
        [HttpGet("status")]
        public ActionResult<IEnumerable<Zlecenie>> GetZleceniaWgStatusu([FromQuery] StatusZlecenia status)
        {
            var zlecenia = serwis.PobierzZleceniaWgStatusu(status);
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/uzytkownik?uzytkownikId=5&jakoZleceniodawca=true
        [HttpGet("uzytkownik")]
        public ActionResult<IEnumerable<Zlecenie>> GetZleceniaUzytkownika(
            [FromQuery] int uzytkownikId,
            [FromQuery] bool jakoZleceniodawca)
        {
            var zlecenia = serwis.PobierzZleceniaUzytkownika(uzytkownikId, jakoZleceniodawca);
            return Ok(zlecenia);
        }
    }
}
