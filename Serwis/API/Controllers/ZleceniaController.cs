using API.DTO;
using IBLL;
using Microsoft.AspNetCore.Authorization;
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
        public async Task<ActionResult<IEnumerable<Zlecenie>>> GetWszystkie()
        {
            var zlecenia = await zleceniaService.PobierzPosortowaneZlecenia();
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Zlecenie>> GetPoId(int id)
        {
            var zlecenie = await zleceniaService.PobierzZleceniePoId(id);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");
            return Ok(zlecenie);
        }


        // GET: api/zlecenia/liczba
        [HttpGet("liczba")]
        public async Task<ActionResult<int>> GetLiczbaZlecen()
        {
            var liczba = await zleceniaService.PoliczZlecenia();
            return Ok(liczba);
        }

        // GET: api/zlecenia/status?status=Nowe
        [HttpGet("status")]
        public async Task<ActionResult<IEnumerable<Zlecenie>>> GetZleceniaWgStatusu([FromQuery] StatusZlecenia status)
        {
            var zlecenia = await zleceniaService.PobierzZleceniaWgStatusu(status);
            return Ok(zlecenia);
        }

        // GET: api/zlecenia/uzytkownik?uzytkownikId=5&jakoZleceniodawca=true
        [HttpGet("uzytkownik")]
        public async Task<ActionResult<IEnumerable<Zlecenie>>> GetZleceniaUzytkownika(
            [FromQuery] int uzytkownikId,
            [FromQuery] bool jakoZleceniodawca)
        {
            var zlecenia = await zleceniaService.PobierzZleceniaUzytkownika(uzytkownikId, jakoZleceniodawca);
            return Ok(zlecenia);
        }

        //POST: api/zlecenia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Zlecenie>> DodajZlecenie([FromBody] ZleceniePostDTO zleceniePostDTO)
        {
            if (zleceniePostDTO == null)
                return BadRequest("Zlecenie nie może być puste");

            var zleceniodawca = await uzytkownicyService.PobierzPoId(zleceniePostDTO.ZleceniodawcaId);
            if (zleceniodawca == null)
                return NotFound("Zleceniodawca o takim id nie istnieje");

            var zlecenie = new Zlecenie
            {
                Opis = zleceniePostDTO.Opis,
                Status = zleceniePostDTO.Status,
                ZleceniodawcaId = zleceniePostDTO.ZleceniodawcaId,
                WykonawcaId = zleceniePostDTO.WykonawcaId,
            };

            await zleceniaService.Dodaj(zlecenie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zlecenie.ZlecenieId }, zlecenie);
        }

        //PUT: api/zlecenia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Pracownik")]
        public async Task<IActionResult> AktualizujZlecenie(int id, [FromBody] ZleceniePutDTO zlecenieDTO)
        {
            if(zlecenieDTO == null)
                return BadRequest("Zlecenie nie może być puste");

            var istniejacy = await zleceniaService.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var wykonawca = await uzytkownicyService.PobierzPoId(zlecenieDTO.WykonawcaId);
            if (wykonawca == null)
                return NotFound("Wykonawca o takim id nie istnieje");

            var zleceniodawca = await uzytkownicyService.PobierzPoId(zlecenieDTO.ZleceniodawcaId);
            if (zleceniodawca == null)
                return NotFound("Zleceniodawca o takim id nie istnieje");

            istniejacy.Opis = zlecenieDTO.Opis;
            istniejacy.Status = zlecenieDTO.Status;
            istniejacy.ZleceniodawcaId = zlecenieDTO.ZleceniodawcaId;
            istniejacy.WykonawcaId = zlecenieDTO.WykonawcaId;

            await zleceniaService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zlecenia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UsunZlecenie(int id)
        {
            var istniejacy = await zleceniaService.PobierzZleceniePoId(id);
            if (istniejacy == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            await zleceniaService.Usun(id);
            return NoContent();
        }
    }
}
