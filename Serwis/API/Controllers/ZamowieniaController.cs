using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IDAL;
using IBLL;
using Model;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZamowieniaController : ControllerBase
    {
        private readonly IZarzadzanieZamowieniami serwis;

        public ZamowieniaController(IZarzadzanieZamowieniami zarzadzanieZamowieniami)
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
    }
}
