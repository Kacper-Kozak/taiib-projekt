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
        private readonly IZleceniaService zleceniaService;
        private readonly IUzytkownicyService uzytkownicyService;

        public ZleceniaController(IZleceniaService zleceniaService, IUzytkownicyService uzytkownicyService)
        {
            this.zleceniaService = zleceniaService;
            this.uzytkownicyService = uzytkownicyService;
        }

        // GET: api/zlecenia
        [HttpGet]
        public ActionResult<IEnumerable<Zlecenie>> GetWszystkie()
        {
            var zlecenia = zleceniaService.PobierzPosortowaneZlecenia();
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaZlecen()
        {
            var liczba = zleceniaService.PoliczZlecenia();
            return Ok(liczba);
        }

        // GET: api/zlecenia/status?status=Nowe
        [HttpGet("status")]
        public ActionResult<IEnumerable<Zlecenie>> GetZleceniaWgStatusu([FromQuery] StatusZlecenia status)
        {
            var zlecenia = zleceniaService.PobierzZleceniaWgStatusu(status);
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/uzytkownik?uzytkownikId=5&jakoZleceniodawca=true
        [HttpGet("uzytkownik")]
        public ActionResult<IEnumerable<Zlecenie>> GetZleceniaUzytkownika(
            [FromQuery] int uzytkownikId,
            [FromQuery] bool jakoZleceniodawca)
        {
            var zlecenia = zleceniaService.PobierzZleceniaUzytkownika(uzytkownikId, jakoZleceniodawca);
            return Ok(zlecenia);
        }

        //POST: api/zlecenia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Zlecenie> DodajZlecenie([FromBody] ZlecenieDTO zlecenieDTO)
        {
            if (zlecenieDTO == null)
                return BadRequest("Zlecenie nie może być puste");

            var wykonawca = uzytkownicyService.PobierzPoId(zlecenieDTO.WykonawcaId);
            if (wykonawca == null)
                return NotFound("Wykonawca o takim id nie istnieje");

            var zleceniodawca = uzytkownicyService.PobierzPoId(zlecenieDTO.ZleceniodawcaId);
            if (zleceniodawca == null)
                return NotFound("Zleceniodawca o takim id nie istnieje");

            var zlecenie = new Zlecenie
            {
                Opis = zlecenieDTO.Opis,
                Status = zlecenieDTO.Status,
                ZleceniodawcaId = zlecenieDTO.ZleceniodawcaId,
                WykonawcaId = zlecenieDTO.WykonawcaId,
            };

            zleceniaService.Dodaj(zlecenie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zlecenie.ZlecenieId }, zlecenie);
        }

        //PUT: api/zlecenia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AktualizujZlecenie(int id, [FromBody] ZlecenieDTO zlecenieDTO)
        {
            if(zlecenieDTO == null)
                return BadRequest("Zlecenie nie może być puste");

            var istniejacy = zleceniaService.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var wykonawca = uzytkownicyService.PobierzPoId(zlecenieDTO.WykonawcaId);
            if (wykonawca == null)
                return NotFound("Wykonawca o takim id nie istnieje");

            var zleceniodawca = uzytkownicyService.PobierzPoId(zlecenieDTO.ZleceniodawcaId);
            if (zleceniodawca == null)
                return NotFound("Zleceniodawca o takim id nie istnieje");

            istniejacy.Opis = zlecenieDTO.Opis;
            istniejacy.Status = zlecenieDTO.Status;
            istniejacy.ZleceniodawcaId = zlecenieDTO.ZleceniodawcaId;
            istniejacy.WykonawcaId = zlecenieDTO.WykonawcaId;

            zleceniaService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zlecenia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunZlecenie(int id)
        {
            var istniejacy = zleceniaService.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            zleceniaService.Usun(id);
            return NoContent();
        }
    }
}
