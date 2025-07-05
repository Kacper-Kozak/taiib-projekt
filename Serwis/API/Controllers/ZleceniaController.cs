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
            var zlecenia = serwis.PobierzPosortowaneZlecenia();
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

        //POST: api/zlecenia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Zlecenie> DodajZlecenie([FromBody] Zlecenie zlecenie)
        {
            if (zlecenie == null)
                return BadRequest("Zlecenie nie może być puste");

            serwis.Dodaj(zlecenie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zlecenie.ZlecenieId }, zlecenie);
        }

        //PUT: api/zlecenia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AktualizujZlecenie(int id, [FromBody] Zlecenie zlecenie)
        {
            var istniejacy = serwis.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return BadRequest("Zlecenie o takim id nie istnieje");

            if (zlecenie == null || zlecenie.ZlecenieId != id)
                return BadRequest("Nieprawidłowe dane");

            serwis.Aktualizuj(zlecenie);
            return NoContent();
        }

        //DELETE: api/zlecenia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UsunZlecenie(int id)
        {
            var istniejacy = serwis.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return BadRequest("Zlecenie o takim id nie istnieje");

            serwis.Usun(id);
            return NoContent();
        }
    }
}
