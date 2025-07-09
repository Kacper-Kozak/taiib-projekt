using API.DTO;
using BLL;
using IBLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WiadomosciController : ControllerBase
    {
        private readonly IWiadomosciService wiadomosciService;
        private readonly IUzytkownicyService uzytkownicyService;
        private readonly IZleceniaService zleceniaService;

        public WiadomosciController(IWiadomosciService wiadomosciWSerwisie, IUzytkownicyService uzytkownicyService, IZleceniaService zleceniaService)
        {
            this.wiadomosciService = wiadomosciWSerwisie;
            this.uzytkownicyService = uzytkownicyService;
            this.zleceniaService = zleceniaService;
        }

        // GET: api/wiadomosci
        [HttpGet]
        public ActionResult<IEnumerable<Wiadomosc>> GetWszystkie()
        {
            var wiadomosci = wiadomosciService.PobierzWszystkieWiadomosci();
            return Ok(wiadomosci);
        }

        //Można zamienić/dodać endpoint do szukania Wiadomości po nazwie użytkownika
        //Wtedy URL wyglądałby tak: api/wiadomosci/Marek
        //Trzeba by dodać metodę w repo/serwisie Wiadomości do szukania po nazwie
        // i dać [HttpGet("{nadawca}")] w kontrolerze. Analogicznie do Adresata i Zlecenia

        // GET: api/wiadomosci/nadawca/1
        [HttpGet("nadawca/{nadawcaId}")]
        public ActionResult<IEnumerable<Wiadomosc>> GetPoNadawcy(int nadawcaId)
        {
            var wiadomosci = wiadomosciService.PobierzWiadomosciPoNadawcy(nadawcaId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/adresat/1
        [HttpGet("adresat/{adresatId}")]
        public ActionResult<IEnumerable<Wiadomosc>> GetPoAdresacie(int adresatId)
        {
            var wiadomosci = wiadomosciService.PobierzWiadomosciPoAdresacie(adresatId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/zlecenie/1
        [HttpGet("zlecenie/{zlecenieId}")]
        public ActionResult<IEnumerable<Wiadomosc>> GetPoZleceniu(int zlecenieId)
        {
            var wiadomosci = wiadomosciService.PobierzWiadomosciPoZleceniu(zlecenieId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/1
        [HttpGet("{id}")]
        public ActionResult<Wiadomosc> GetPoId(int id)
        {
            var wiadomosc = wiadomosciService.PobierzWiadomoscPoId(id);
            if (wiadomosc == null)
                return NotFound();

            return Ok(wiadomosc);
        }

        // POST: api/wiadomosci
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Post([FromBody] WiadomoscDTO wiadomoscDTO)
        {
            if (wiadomoscDTO == null)
                return BadRequest("Wiadomość nie może być pusta");

            var zlecenie = zleceniaService.PobierzZleceniePoId(wiadomoscDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var nadawca = uzytkownicyService.PobierzPoId(wiadomoscDTO.NadawcaId);
            if (nadawca == null)
                return NotFound("Nadawca o takim id nie istnieje");

            var adresat = uzytkownicyService.PobierzPoId(wiadomoscDTO.AdresatId);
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

            wiadomosciService.DodajWiadomosc(wiadomosc);
            return CreatedAtAction(nameof(GetPoId), new { id = wiadomosc.WiadomoscId }, wiadomosc);
        }

        // PUT: api/wiadomosci/1
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Put(int id, [FromBody] WiadomoscDTO wiadomoscDTO)
        {
            if (wiadomoscDTO == null)
                return BadRequest("Wiadomość nie może być pusty");

            var istniejacy = wiadomosciService.PobierzWiadomoscPoId(id);
            if (istniejacy == null)
                return NotFound("Wiadomość o takim id nie istnieje");

            var zlecenie = zleceniaService.PobierzZleceniePoId(wiadomoscDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var nadawca = uzytkownicyService.PobierzPoId(wiadomoscDTO.NadawcaId);
            if (nadawca == null)
                return NotFound("Nadawca o takim id nie istnieje");

            var adresat = uzytkownicyService.PobierzPoId(wiadomoscDTO.AdresatId);
            if (adresat == null)
                return NotFound("Adresat o takim id nie istnieje");

            istniejacy.Tresc = wiadomoscDTO.Tresc;
            istniejacy.DataWyslania = wiadomoscDTO.DataWyslania;
            istniejacy.NadawcaId = wiadomoscDTO.NadawcaId;
            istniejacy.AdresatId = wiadomoscDTO.AdresatId;
            istniejacy.ZlecenieId = wiadomoscDTO.ZlecenieId;

            wiadomosciService.AktualizujWiadomosc(istniejacy);
            return NoContent();
        }

        // DELETE: api/wiadomosci/1
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var istniejacy = wiadomosciService.PobierzWiadomoscPoId(id);
            if (istniejacy == null)
                return NotFound("Wiadomość o takim id nie istnieje");

            wiadomosciService.UsunWiadomosc(id);
            return NoContent();
        }

        // POST: api/wiadomosci/wyslij
        [HttpPost("wyslij")]
        public IActionResult Wyslij([FromQuery] int nadawcaId, [FromQuery] int adresatId, [FromQuery] int zlecenieId, [FromBody] string tresc)
        {
            if (string.IsNullOrWhiteSpace(tresc))
                return BadRequest("Treść wiadomości nie może być pusta.");

            wiadomosciService.WyslijWiadomosc(nadawcaId, adresatId, zlecenieId, tresc);
            return Ok();
        }

        // GET: api/wiadomosci/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczba()
        {
            int liczba = wiadomosciService.PoliczWiadomosci();
            return Ok(liczba);
        }
    }
}

