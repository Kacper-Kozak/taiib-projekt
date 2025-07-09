using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IDAL;
using IBLL;
using Model;
using API.DTO;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public ActionResult<IEnumerable<Zamowienie>> GetWszystkie()
        {
            var zamowienia = zamowieniaService.PobierzPosortowaneZamowienia();
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/ile
        [HttpGet("ile")]
        public ActionResult<int> GetLiczbaZamowien()
        {
            var liczba = zamowieniaService.PoliczZamowienia();
            return Ok(liczba);
        }

        // GET: api/zamowienia/data/malejaco
        [HttpGet("data/malejaco")]
        public ActionResult<IEnumerable<Zamowienie>> GetSortPoDacieMalejaco(DateTime data) //ToDo: naprawić działanie DateTime - Zamienić na Date albo przedział czasu
        {
            var zamowienia = zamowieniaService.PobierzZamowieniaSortPoDacieMal(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data/rosnaco
        [HttpGet("data/rosnaco")]
        public ActionResult<IEnumerable<Zamowienie>> GetSortPoDacieRosnaco(DateTime data)
        {
            var zamowienia = zamowieniaService.PobierzZamowieniaSortPoDacieRos(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data
        [HttpGet("data")]
        public ActionResult<IEnumerable<Zamowienie>> GetWgDaty(DateTime data)
        {
            var zamowienia = zamowieniaService.PobierzZamowieniaWgDaty(data);
            return Ok(zamowienia);
        }

        //POST: api/zamowienia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Zamowienie> DodajZamowienie([FromBody] ZamowienieDTO zamowienieDTO)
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
                var istniejacy = zasobyService.PobierzZasobPoId(id);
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

            zamowieniaService.Dodaj(zamowienie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zamowienie.ZamowienieId }, zamowienie);
        }

        //PUT: api/zamowienia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult AktualizujZamowienie(int id, [FromBody] ZamowienieDTO zamowienieDTO)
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
                var istniejacyZasob = zasobyService.PobierzZasobPoId(zasobId);
                if (istniejacyZasob == null)
                    return NotFound("Jeden z powiązanych zasobów nie istnieje");

                var zamowienieZasob = new ZamowienieZasob
                {
                    ZasobId = istniejacyZasob.ZasobId,
                    Ilosc = istniejacyZasob.Ilosc,
                };

                powiazaneZasoby.Add(zamowienieZasob);
            }

            var istniejacy = zamowieniaService.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            istniejacy.Data = zamowienieDTO.Data;
            istniejacy.PowiazaneZasoby = powiazaneZasoby;

            zamowieniaService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zamowienia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunZamowienie(int id)
        {
            var istniejacy = zamowieniaService.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            zamowieniaService.Usun(id);
            return NoContent();
        }
    }
}
