using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IDAL;
using IBLL;
using Model;
using API.DTO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Pracownik")]
    public class ZamowieniaController : ControllerBase
    {
        private readonly IZamowieniaService zamowieniaService;
        private readonly IZasobyService zasobyService;

        public ZamowieniaController(IZamowieniaService zamowieniaService, IZasobyService zasobyService)
        {
            this.zamowieniaService = zamowieniaService;
            this.zasobyService = zasobyService;
        }

        // GET: api/zamowienia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zamowienie>>> GetWszystkie()
        {
            var zamowienia = await zamowieniaService.PobierzPosortowaneZamowienia();
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/ile
        [HttpGet("ile")]
        public async Task<ActionResult<int>> GetLiczbaZamowien()
        {
            var liczba = await zamowieniaService.PoliczZamowienia();
            return Ok(liczba);
        }

        // GET: api/zamowienia/data/malejaco
        [HttpGet("data/malejaco")]
        public async Task<ActionResult<IEnumerable<Zamowienie>>> GetSortPoDacieMalejaco(DateTime data)
        {
            var zamowienia = await zamowieniaService.PobierzZamowieniaSortPoDacieMal(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data/rosnaco
        [HttpGet("data/rosnaco")]
        public async Task<ActionResult<IEnumerable<Zamowienie>>> GetSortPoDacieRosnaco(DateTime data)
        {
            var zamowienia = await zamowieniaService.PobierzZamowieniaSortPoDacieRos(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data
        [HttpGet("data")]
        public async Task<ActionResult<IEnumerable<Zamowienie>>> GetWgDaty(DateTime data)
        {
            var zamowienia = await zamowieniaService.PobierzZamowieniaWgDaty(data);
            return Ok(zamowienia);
        }

        //POST: api/zamowienia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Zamowienie>> DodajZamowienie([FromBody] ZamowienieDTO zamowienieDTO)
        {
            if (zamowienieDTO == null)
                return BadRequest("Zamówienie nie może być puste");

            if (zamowienieDTO.ZasobyId == null || zamowienieDTO.ZasobyId.Length == 0)
                return BadRequest("Lista zasobów nie może być pusta");

            if (zamowienieDTO.ZasobyId.Distinct().Count() != zamowienieDTO.ZasobyId.Length)
                return BadRequest("Lista zasobów zawiera duplikaty");

            ICollection<ZamowienieZasob> powiazaneZasoby = [];

            foreach(var id in zamowienieDTO.ZasobyId)
            {
                var istniejacy = await zasobyService.PobierzZasobPoId(id);
                if(istniejacy == null)
                    return NotFound("Jeden z powiązanych zasobów nie istnieje");

                var zamowienieZasob = new ZamowienieZasob
                {
                    ZasobId = istniejacy.ZasobId,
                    Ilosc = istniejacy.Ilosc,
                };

                powiazaneZasoby.Add(zamowienieZasob);
            }

            var zamowienie = new Zamowienie
            {
                Data = zamowienieDTO.Data,
                PowiazaneZasoby = powiazaneZasoby,
            };

            await zamowieniaService.Dodaj(zamowienie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zamowienie.ZamowienieId }, zamowienie);
        }

        //PUT: api/zamowienia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AktualizujZamowienie(int id, [FromBody] ZamowienieDTO zamowienieDTO)
        {
            if(zamowienieDTO == null)
                return BadRequest("Zamówienie nie może być puste");

            if (zamowienieDTO.ZasobyId == null || zamowienieDTO.ZasobyId.Length == 0)
                return BadRequest("Lista zasobów nie może być pusta");

            if (zamowienieDTO.ZasobyId.Distinct().Count() != zamowienieDTO.ZasobyId.Length)
                return BadRequest("Lista zasobów zawiera duplikaty");

            ICollection<ZamowienieZasob> powiazaneZasoby = [];

            foreach (var zasobId in zamowienieDTO.ZasobyId)
            {
                var istniejacyZasob = await zasobyService.PobierzZasobPoId(zasobId);
                if (istniejacyZasob == null)
                    return NotFound("Jeden z powiązanych zasobów nie istnieje");

                var zamowienieZasob = new ZamowienieZasob
                {
                    ZasobId = istniejacyZasob.ZasobId,
                    Ilosc = istniejacyZasob.Ilosc,
                };

                powiazaneZasoby.Add(zamowienieZasob);
            }

            var istniejacy = await zamowieniaService.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            istniejacy.Data = zamowienieDTO.Data;
            istniejacy.PowiazaneZasoby = powiazaneZasoby;

            await zamowieniaService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zamowienia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UsunZamowienie(int id)
        {
            var istniejacy = await zamowieniaService.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            await zamowieniaService.Usun(id);
            return NoContent();
        }
    }
}
