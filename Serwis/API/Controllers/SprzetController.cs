using IBLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SprzetController : ControllerBase
    {

        private readonly IZarzadzanieSprzetem serwis;

        public SprzetController(IZarzadzanieSprzetem zarzadzanieSprzetem)
        {
            serwis = zarzadzanieSprzetem;
        }

        //GET: api/sprzet
        [HttpGet]
        public ActionResult<IEnumerable<Sprzet>> GetWszystko()
        {
            var sprzety = serwis.PobierzPosortowaneSprzety();
            return Ok(sprzety);
        }

        //GET: api/sprzet/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaSprzetow()
        {
            var liczba = serwis.PoliczSprzety();
            return Ok(liczba);
        }

        //POST: api/sprzet
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Sprzet> DodajSprzet([FromBody] Sprzet sprzet)
        {
            if (sprzet == null)
                return BadRequest("Sprzęt nie może być pusty");

            serwis.Dodaj(sprzet);
            return CreatedAtAction(nameof(GetWszystko), new { id = sprzet.SprzetId }, sprzet);
        }

        //PUT: api/sprzet/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AktualizujSprzet(int id, [FromBody] Sprzet sprzet)
        {
            var istniejacy = serwis.PobierzSprzetPoId(id);
            if (istniejacy == null)
                return BadRequest("Sprzęt o takim id nie istnieje");

            if (sprzet == null || sprzet.SprzetId != id)
                return BadRequest("Nieprawidłowe dane");

            serwis.Aktualizuj(sprzet);
            return NoContent();
        }

        //DELETE: api/sprzet/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult UsunSprzet(int id)
        {
            var istniejacy = serwis.PobierzSprzetPoId(id);
            if (istniejacy == null)
                return BadRequest("Sprzęt o takim id nie istnieje");

            serwis.Usun(id);
            return NoContent();
        }
    }
}