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
	[Authorize]
    public class ZasobyController : ControllerBase
    {
        private readonly IZasobyService serwis;

        public ZasobyController(IZasobyService zarzadzanieZasobami)
        {
            serwis = zarzadzanieZasobami;
        }

        // GET: api/zasoby
        [HttpGet]
        public ActionResult<IEnumerable<Zasob>> GetWszystkie()
        {
            var zasoby = serwis.PobierzPosortowaneZasoby();
            return Ok(zasoby);
        }

        // GET: api/zasoby/ponizej-stanu/10
        [HttpGet("ponizej-stanu/{minimalnyStan}")]
        public ActionResult<IEnumerable<Zasob>> GetPonizejStanu(int minimalnyStan)
        {
            var zasoby = serwis.PobierzZasobyPonizejStanu(minimalnyStan);
            return Ok(zasoby);
        }

        // GET: api/zasoby/{id}
        [HttpGet("{id}")]
        public ActionResult<Zasob> GetZasob(int id)
        {
            var zasob = serwis.PobierzZasobPoId(id);
            if (zasob == null)
                return NotFound();

            return Ok(zasob);
        }

        // GET: api/zasoby/ileTypow      (liczy ile jest typów zasobów)
        [HttpGet("ileTypow")]
        public ActionResult<int> GetLiczbaZasobow()
        {
            int liczba = serwis.PoliczZasoby();
            return Ok(liczba);
        }

        // GET: api/zasoby/suma         (liczy ile jest zasobów biorąc pod uwagę pole ilość w zasobie)
        [HttpGet("suma")]
        public ActionResult<int> GetSumarycznaIlosc()
        {
            int suma = serwis.SumarycznaIloscZasobow();
            return Ok(suma);
        }

        //POST: api/zasoby
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Zasob> DodajZasob([FromBody] ZasobDTO zasobDTO)
        {
            if (zasobDTO == null)
                return BadRequest("Zasób nie może być pusty");

            var zasob = new Zasob
            {
                Nazwa = zasobDTO.Nazwa,
                Ilosc = zasobDTO.Ilosc,
            };

            serwis.Dodaj(zasob);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zasob.ZasobId }, zasob);
        }

        //PUT: api/zasoby/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult AktualizujZasob(int id, [FromBody] ZasobDTO zasobDTO)
        {
            var istniejacy = serwis.PobierzZasobPoId(id);
            if (istniejacy == null)
                return NotFound("Sprzęt o takim id nie istnieje");

            istniejacy.Nazwa = zasobDTO.Nazwa;
            istniejacy.Ilosc = zasobDTO.Ilosc;

            serwis.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zasoby/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunZasob(int id)
        {
            var istniejacy = serwis.PobierzZasobPoId(id);
            if (istniejacy == null)
                return NotFound("Zasób o takim id nie istnieje");

            serwis.Usun(id);
            return NoContent();
        }
    }
}
