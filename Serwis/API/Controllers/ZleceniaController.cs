using API.DTO;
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
        private readonly IZleceniaService serwis;

        public ZleceniaController(IZleceniaService zarzadzanieZleceniami)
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
        public ActionResult<Zlecenie> DodajZlecenie([FromBody] ZlecenieDTO zlecenieDTO)
        {
            if (zlecenieDTO == null)
                return BadRequest("Zlecenie nie może być puste");

            var zlecenie = new Zlecenie
            {
                Opis = zlecenieDTO.Opis,
                Status = zlecenieDTO.Status,
                ZleceniodawcaId = zlecenieDTO.ZleceniodawcaId,
                WykonawcaId = zlecenieDTO.WykonawcaId,
            };

            serwis.Dodaj(zlecenie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zlecenie.ZlecenieId }, zlecenie);
        }

        //PUT: api/zlecenia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult AktualizujZlecenie(int id, [FromBody] ZlecenieDTO zlecenieDTO)
        {
            var istniejacy = serwis.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            istniejacy.Opis = zlecenieDTO.Opis;
            istniejacy.Status = zlecenieDTO.Status;
            istniejacy.ZleceniodawcaId = zlecenieDTO.ZleceniodawcaId;
            istniejacy.WykonawcaId = zlecenieDTO.WykonawcaId;

            serwis.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zlecenia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunZlecenie(int id)
        {
            var istniejacy = serwis.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            serwis.Usun(id);
            return NoContent();
        }
    }
}
