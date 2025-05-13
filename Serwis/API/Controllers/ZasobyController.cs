using IBLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZasobyController : ControllerBase
    {
        private readonly IZarzadzanieZasobami serwis;

        public ZasobyController(IZarzadzanieZasobami zarzadzanieZasobami)
        {
            serwis = zarzadzanieZasobami;
        }

        // GET: api/zasoby
        [HttpGet]
        public ActionResult<IEnumerable<Zasob>> GetWszystkie()
        {
            var zasoby = serwis.PobierzWszystkiePosortowane();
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
            var zasob = serwis.PobierzZasobZeZamowieniami(id);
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
    }
}
