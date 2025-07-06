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
        private readonly IZamowieniaService serwis;

        public ZamowieniaController(IZamowieniaService zarzadzanieZamowieniami)
        {
            serwis = zarzadzanieZamowieniami;
        }

        // GET: api/zamowienia
        [HttpGet]
        public ActionResult<IEnumerable<Zamowienie>> GetWszystkie()
        {
            var zamowienia = serwis.PobierzPosortowaneZamowienia();
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/ile
        [HttpGet("ile")]
        public ActionResult<int> GetLiczbaZamowien()
        {
            var liczba = serwis.PoliczZamowienia();
            return Ok(liczba);
        }

        // GET: api/zamowienia/data/malejaco
        [HttpGet("data/malejaco")]
        public ActionResult<IEnumerable<Zamowienie>> GetSortPoDacieMalejaco(DateTime data) //ToDo: naprawić działanie DateTime - Zamienić na Date albo przedział czasu
        {
            var zamowienia = serwis.PobierzZamowieniaSortPoDacieMal(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data/rosnaco
        [HttpGet("data/rosnaco")]
        public ActionResult<IEnumerable<Zamowienie>> GetSortPoDacieRosnaco(DateTime data)
        {
            var zamowienia = serwis.PobierzZamowieniaSortPoDacieRos(data);
            return Ok(zamowienia);
        }

        // GET: api/zamowienia/data
        [HttpGet("data")]
        public ActionResult<IEnumerable<Zamowienie>> GetWgDaty(DateTime data)
        {
            var zamowienia = serwis.PobierzZamowieniaWgDaty(data);
            return Ok(zamowienia);
        }

        //POST: api/zamowienia
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Zamowienie> DodajZamowienie([FromBody] ZamowienieDTO zamowienieDTO)
        {
            if (zamowienieDTO == null)
                return BadRequest("Zamówienie nie może być puste");

            var zamowienie = new Zamowienie
            {
                Data = zamowienieDTO.Data,
            };

            serwis.Dodaj(zamowienie);
            return CreatedAtAction(nameof(GetWszystkie), new { id = zamowienie.ZamowienieId }, zamowienie);
        }

        //PUT: api/zamowienia/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult AktualizujZamowienie(int id, [FromBody] ZamowienieDTO zamowienieDTO)
        {
            var istniejacy = serwis.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            istniejacy.Data = zamowienieDTO.Data;

            serwis.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/zamowienia/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunZamowienie(int id)
        {
            var istniejacy = serwis.PobierzZamowieniePoId(id);
            if (istniejacy == null)
                return NotFound("Zamówienie o takim id nie istnieje");

            serwis.Usun(id);
            return NoContent();
        }
    }
}
