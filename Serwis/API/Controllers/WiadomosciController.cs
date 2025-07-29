using API.DTO;
using BLL;
using IBLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WiadomosciController : ControllerBase
    {
        private readonly IWiadomosciService wiadomosciService;
        private readonly IUzytkownicyService uzytkownicyService;
        private readonly IZleceniaService zleceniaService;

        public WiadomosciController(IWiadomosciService wiadomosciService, IUzytkownicyService uzytkownicyService, IZleceniaService zleceniaService)
        {
            this.wiadomosciService = wiadomosciService;
            this.uzytkownicyService = uzytkownicyService;
            this.zleceniaService = zleceniaService;
        }

        // GET: api/wiadomosci
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Wiadomosc>>> GetWszystkieAsync()
        {
            var wiadomosci = await wiadomosciService.PobierzWszystkieWiadomosci();
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/nadawca/1
        [HttpGet("nadawca/{nadawcaId}")]
        public async Task<ActionResult<IEnumerable<Wiadomosc>>> GetPoNadawcy(int nadawcaId)
        {
            var wiadomosci = await wiadomosciService.PobierzWiadomosciPoNadawcy(nadawcaId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/adresat/1
        [HttpGet("adresat/{adresatId}")]
        public async Task<ActionResult<IEnumerable<Wiadomosc>>> GetPoAdresacie(int adresatId)
        {
            var wiadomosci = await wiadomosciService.PobierzWiadomosciPoAdresacie(adresatId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/zlecenie/1
        [HttpGet("zlecenie/{zlecenieId}")]
        public async Task<ActionResult<IEnumerable<Wiadomosc>>> GetPoZleceniu(int zlecenieId)
        {
            var wiadomosci = await wiadomosciService.PobierzWiadomosciPoZleceniu(zlecenieId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Wiadomosc>> GetPoId(int id)
        {
            var wiadomosc = await wiadomosciService.PobierzWiadomoscPoId(id);
            if (wiadomosc == null)
                return NotFound();

            return Ok(wiadomosc);
        }

        // POST: api/wiadomosci
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] WiadomoscDTO wiadomoscDTO)
        {
            if (wiadomoscDTO == null)
                return BadRequest("Wiadomość nie może być pusta");

            var zlecenie = await zleceniaService.PobierzZleceniePoId(wiadomoscDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var nadawca = await uzytkownicyService.PobierzPoId(wiadomoscDTO.NadawcaId);
            if (nadawca == null)
                return NotFound("Nadawca o takim id nie istnieje");

            var adresat = await uzytkownicyService.PobierzPoId(wiadomoscDTO.AdresatId);
            if (adresat == null)
                return NotFound("Adresat o takim id nie istnieje");

            var wiadomosc = new Wiadomosc
            {
                Tresc = wiadomoscDTO.Tresc,
                DataWyslania = wiadomoscDTO.DataWyslania,
                NadawcaId = wiadomoscDTO.NadawcaId,
                AdresatId = wiadomoscDTO.AdresatId,
                ZlecenieId = wiadomoscDTO.ZlecenieId,
            };

            await wiadomosciService.DodajWiadomosc(wiadomosc);
            return CreatedAtAction(nameof(GetPoId), new { id = wiadomosc.WiadomoscId }, wiadomosc);
        }

        // PUT: api/wiadomosci/1
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Put(int id, [FromBody] WiadomoscDTO wiadomoscDTO)
        {
            if (wiadomoscDTO == null)
                return BadRequest("Wiadomość nie może być pusty");

            var istniejacy = await wiadomosciService.PobierzWiadomoscPoId(id);
            if (istniejacy == null)
                return NotFound("Wiadomość o takim id nie istnieje");

            var zlecenie = await zleceniaService.PobierzZleceniePoId(wiadomoscDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var nadawca = await uzytkownicyService.PobierzPoId(wiadomoscDTO.NadawcaId);
            if (nadawca == null)
                return NotFound("Nadawca o takim id nie istnieje");

            var adresat = await uzytkownicyService.PobierzPoId(wiadomoscDTO.AdresatId);
            if (adresat == null)
                return NotFound("Adresat o takim id nie istnieje");

            istniejacy.Tresc = wiadomoscDTO.Tresc;
            istniejacy.DataWyslania = wiadomoscDTO.DataWyslania;
            istniejacy.NadawcaId = wiadomoscDTO.NadawcaId;
            istniejacy.AdresatId = wiadomoscDTO.AdresatId;
            istniejacy.ZlecenieId = wiadomoscDTO.ZlecenieId;

            await wiadomosciService.AktualizujWiadomosc(istniejacy);
            return NoContent();
        }

        // DELETE: api/wiadomosci/1
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var istniejacy = await wiadomosciService.PobierzWiadomoscPoId(id);
            if (istniejacy == null)
                return NotFound("Wiadomość o takim id nie istnieje");

            await wiadomosciService.UsunWiadomosc(id);
            return NoContent();
        }

        // POST: api/wiadomosci/wyslij
        [HttpPost("wyslij")]
        public async Task<IActionResult> Wyslij([FromQuery] int nadawcaId, [FromQuery] int adresatId, [FromQuery] int zlecenieId, [FromBody] string tresc)
        {
            if (string.IsNullOrWhiteSpace(tresc))
                return BadRequest("Treść wiadomości nie może być pusta.");

            var zlecenie = await zleceniaService.PobierzZleceniePoId(zlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var nadawca = await uzytkownicyService.PobierzPoId(nadawcaId);
            if (nadawca == null)
                return NotFound("Nadawca o takim id nie istnieje");

            var adresat = await uzytkownicyService.PobierzPoId(adresatId);
            if (adresat == null)
                return NotFound("Adresat o takim id nie istnieje");

            await wiadomosciService.WyslijWiadomosc(nadawcaId, adresatId, zlecenieId, tresc);
            return Ok();
        }

        // GET: api/wiadomosci/liczba
        [HttpGet("liczba")]
        public async Task<ActionResult<int>> GetLiczba()
        {
            int liczba = await wiadomosciService.PoliczWiadomosci();
            return Ok(liczba);
        }
    }
}

