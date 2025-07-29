using API.DTO;
using IBLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Pracownik")]
    public class ZasobyController : ControllerBase
    {
        private readonly IZasobyService zasobyService;

        public ZasobyController(IZasobyService zasobyService)
        {
            this.zasobyService = zasobyService;
        }

        // GET: api/zasoby
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zasob>>> GetWszystkie()
        {
            var zasoby = await zasobyService.PobierzPosortowaneZasoby();
            return Ok(zasoby);
        }

        // GET: api/zasoby/ponizej-stanu/10
        [HttpGet("ponizej-stanu/{minimalnyStan}")]
        public async Task<ActionResult<IEnumerable<Zasob>>> GetPonizejStanu(int minimalnyStan)
        {
            var zasoby = await zasobyService.PobierzZasobyPonizejStanu(minimalnyStan);
            return Ok(zasoby);
        }

        // GET: api/zasoby/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Zasob>> GetZasob(int id)
        {
            var zasob = await zasobyService.PobierzZasobPoId(id);
            if (zasob == null)
                return NotFound();

            return Ok(zasob);
        }

        // GET: api/zasoby/ileTypow      (liczy ile jest typów zasobów)
        [HttpGet("ileTypow")]
        public async Task<ActionResult<int>> GetLiczbaZasobow()
        {
            int liczba = await zasobyService.PoliczZasoby();
            return Ok(liczba);
        }

        // GET: api/zasoby/suma         (liczy ile jest zasobów biorąc pod uwagę pole ilość w zasobie)
        [HttpGet("suma")]
        public async Task<ActionResult<int>> GetSumarycznaIlosc()
        {
            int suma = await zasobyService.SumarycznaIloscZasobow();
            return Ok(suma);
        }

        //POST: api/zasoby
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Zasob>> DodajZasob([FromBody] ZasobDTO zasobDTO)
        {
            if (zasobDTO == null)
                return BadRequest("Zasób nie może być pusty");

            var zasob = new Zasob
            {
                Nazwa = zasobDTO.Nazwa,
                Ilosc = zasobDTO.Ilosc,
            };

            await zasobyService.Dodaj(zasob);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zasob.ZasobId }, zasob);
        }

        //PUT: api/zasoby/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AktualizujZasob(int id, [FromBody] ZasobDTO zasobDTO)
        {
            if (zasobDTO == null)
                return BadRequest("Zasób nie może być pusty");

            var istniejacy = await zasobyService.PobierzZasobPoId(id);
            if (istniejacy == null)
                return NotFound("Sprzęt o takim id nie istnieje");

            istniejacy.Nazwa = zasobDTO.Nazwa;
            istniejacy.Ilosc = zasobDTO.Ilosc;

            await zasobyService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zasoby/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UsunZasob(int id)
        {
            var istniejacy = await zasobyService.PobierzZasobPoId(id);
            if (istniejacy == null)
                return NotFound("Zasób o takim id nie istnieje");

            await zasobyService.Usun(id);
            return NoContent();
        }
    }
}
