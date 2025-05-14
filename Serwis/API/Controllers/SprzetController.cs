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
            var sprzety = serwis.PobierzWszystkoPosortowane();
            return Ok(sprzety);
        }

        //GET: api/sprzet/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaSprzetow()
        {
            var liczba = serwis.PoliczSprzety();
            return Ok(liczba);
        }
    }
}
