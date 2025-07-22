using API.DTO;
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

        private readonly ISprzetService sprzetService;
        private readonly IZleceniaService zleceniaService;

        public SprzetController(ISprzetService sprzetService, IZleceniaService zleceniaService)
        {
            this.sprzetService = sprzetService;
            this.zleceniaService = zleceniaService;
        }

        //GET: api/sprzet
        [HttpGet]
        public ActionResult<IEnumerable<Sprzet>> GetWszystko()
        {
            var sprzety = sprzetService.PobierzPosortowaneSprzety();
            return Ok(sprzety);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Sprzet> GetPoId(int id)
        {
            var sprzet = sprzetService.PobierzSprzetPoId(id);
            if (sprzet == null)
                return NotFound("Sprzęt o takim id nie istnieje");
            return Ok(sprzet);
        }

        //GET: api/sprzet/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaSprzetow()
        {
            var liczba = sprzetService.PoliczSprzety();
            return Ok(liczba);
        }

        //POST: api/sprzet
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Sprzet> DodajSprzet([FromBody] SprzetDTO sprzetDTO)
        {
            if (sprzetDTO == null)
                return BadRequest("Sprzęt nie może być pusty");

            var zlecenie = zleceniaService.PobierzZleceniePoId(sprzetDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            var sprzet = new Sprzet
            {
                Nazwa = sprzetDTO.Nazwa,
                Typ = sprzetDTO.Typ,
                NrSeryjny = sprzetDTO.NrSeryjny,
                ZlecenieId = sprzetDTO.ZlecenieId,
            };            

            sprzetService.Dodaj(sprzet);
            return CreatedAtAction(nameof(GetWszystko), new { id = sprzet.SprzetId }, sprzet);
        }

        //PUT: api/sprzet/{id}
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult AktualizujSprzet(int id, [FromBody] SprzetDTO sprzetDTO)
        {
            if (sprzetDTO == null)
                return BadRequest("Sprzęt nie może być pusty");

            var istniejacy = sprzetService.PobierzSprzetPoId(id);
            if (istniejacy == null)
                return NotFound("Sprzęt o takim id nie istnieje");

            var zlecenie = zleceniaService.PobierzZleceniePoId(sprzetDTO.ZlecenieId);
            if (zlecenie == null)
                return NotFound("Zlecenie o takim id nie istnieje");

            istniejacy.Nazwa = sprzetDTO.Nazwa;
            istniejacy.Typ = sprzetDTO.Typ;
            istniejacy.NrSeryjny = sprzetDTO.NrSeryjny;
            istniejacy.ZlecenieId = sprzetDTO.ZlecenieId;

            sprzetService.Aktualizuj(istniejacy);
            return NoContent();
        }

        //DELETE: api/sprzet/{id}
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UsunSprzet(int id)
        {
            var istniejacy = sprzetService.PobierzSprzetPoId(id);
            if (istniejacy == null)
                return NotFound("Sprzęt o takim id nie istnieje");

            sprzetService.Usun(id);
            return NoContent();
        }
    }
}