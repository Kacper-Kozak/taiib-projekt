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

        private readonly IWiadomosciWSerwisie serwis;

        public WiadomosciController(IWiadomosciWSerwisie wiadomosciWSerwisie)
        {
            this.serwis = wiadomosciWSerwisie;
        }

        // GET: api/wiadomosci
        [HttpGet]
        public ActionResult<IEnumerable<Wiadomosc>> GetWszystkie()
        {
            var wiadomosci = serwis.PobierzWszystkieWiadomosci();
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
            var wiadomosci = serwis.PobierzWiadomosciPoNadawcy(nadawcaId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/adresat/1
        [HttpGet("adresat/{adresatId}")]
        public ActionResult<IEnumerable<Wiadomosc>> GetPoAdresacie(int adresatId)
        {
            var wiadomosci = serwis.PobierzWiadomosciPoAdresacie(adresatId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/zlecenie/1
        [HttpGet("zlecenie/{zlecenieId}")]
        public ActionResult<IEnumerable<Wiadomosc>> GetPoZleceniu(int zlecenieId)
        {
            var wiadomosci = serwis.PobierzWiadomosciPoZleceniu(zlecenieId);
            return Ok(wiadomosci);
        }

        // GET: api/wiadomosci/1
        [HttpGet("{id}")]
        public ActionResult<Wiadomosc> GetPoId(int id)
        {
            var wiadomosc = serwis.PobierzWiadomoscPoId(id);
            if (wiadomosc == null)
                return NotFound();

            return Ok(wiadomosc);
        }

        // POST: api/wiadomosci
        [HttpPost]
        public IActionResult Post([FromBody] Wiadomosc wiadomosc)
        {
            if (wiadomosc == null)
                return BadRequest();

            serwis.DodajWiadomosc(wiadomosc);
            return CreatedAtAction(nameof(GetPoId), new { id = wiadomosc.WiadomoscId }, wiadomosc);
        }

        // PUT: api/wiadomosci/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Wiadomosc wiadomosc)
        {
            if (wiadomosc == null || wiadomosc.WiadomoscId != id)
                return BadRequest();

            serwis.AktualizujWiadomosc(wiadomosc);
            return NoContent();
        }

        // DELETE: api/wiadomosci/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            serwis.UsunWiadomosc(id);
            return NoContent();
        }

        // POST: api/wiadomosci/wyslij
        [HttpPost("wyslij")]
        public IActionResult Wyslij([FromQuery] int nadawcaId, [FromQuery] int adresatId, [FromQuery] int zlecenieId, [FromBody] string tresc)
        {
            if (string.IsNullOrWhiteSpace(tresc))
                return BadRequest("Treść wiadomości nie może być pusta.");

            serwis.WyslijWiadomosc(nadawcaId, adresatId, zlecenieId, tresc);
            return Ok();
        }

        // GET: api/wiadomosci/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczba()
        {
            int liczba = serwis.PoliczWiadomosci();
            return Ok(liczba);
        }
    }
}

