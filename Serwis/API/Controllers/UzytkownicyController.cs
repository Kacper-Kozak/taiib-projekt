using IBLL;
using Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API.DTO;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UzytkownicyController : ControllerBase
    {
        private readonly IUzytkownicyWSerwisie serwis;

        public UzytkownicyController(IUzytkownicyWSerwisie uzytkownicyWSerwisie)
        {
            serwis = uzytkownicyWSerwisie;
        }

        // GET: api/uzytkownicy
        [HttpGet]
        public ActionResult<IEnumerable<Uzytkownik>> GetWszyscy()
        {
            var uzytkownicy = serwis.PobierzPosortowanychUzytkownikow();
            return Ok(uzytkownicy);
        }

        // GET: api/uzytkownicy/liczba
        [HttpGet("liczba")]
        public ActionResult<int> GetLiczbaUzytkownikow()
        {
            int liczba = serwis.PoliczUzytkownikow();
            return Ok(liczba);
        }

        // GET: api/uzytkownicy/wszyscy
        [HttpGet("wszyscy")]
        public ActionResult<IEnumerable<Uzytkownik>> GetWszyscyBezSortowania()
        {
            var uzytkownicy = serwis.PobierzWszystkich();
            return Ok(uzytkownicy);
        }

        // GET: api/uzytkownicy/5
        [HttpGet("{id}")]
        public ActionResult<Uzytkownik> GetPoId(int id)
        {
            var uzytkownik = serwis.PobierzPoId(id);
            if (uzytkownik == null) return NotFound();
            return Ok(uzytkownik);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Uzytkownik> Dodaj([FromBody] UzytkownikDto uzytkownikDto)
        {
            var uzytkownik = new Uzytkownik
            {
                Nazwa = uzytkownikDto.Nazwa,
                Haslo = uzytkownikDto.Haslo,
                Rola = uzytkownikDto.Rola
            };

            serwis.Dodaj(uzytkownik);
            return CreatedAtAction(nameof(GetPoId), new { id = uzytkownik.UzytkownikId }, uzytkownik);
        }

        // PUT: api/uzytkownicy/5
        [HttpPut("{id}")]
        public IActionResult Aktualizuj(int id, [FromBody] UzytkownikDto uzytkownikDto)
        {
            var existingUser = serwis.PobierzPoId(id);
            if (existingUser == null)
            {
                return NotFound("Użytkownik nie istnieje");
            }

            // Aktualizacja tylko dozwolonych pól
            existingUser.Nazwa = uzytkownikDto.Nazwa;
            existingUser.Rola = uzytkownikDto.Rola;

            // Opcjonalna aktualizacja hasła
            if (!string.IsNullOrEmpty(uzytkownikDto.Haslo))
            {
                existingUser.Haslo = uzytkownikDto.Haslo;
            }

            serwis.Aktualizuj(existingUser);
            return NoContent();
        }


        // DELETE: api/uzytkownicy/5
        [HttpDelete("{id}")]
        public IActionResult Usun(int id)
        {
            serwis.Usun(id);
            return NoContent();
        }

        // POST: api/uzytkownicy/sprawdzhaslo
        [HttpPost("sprawdzhaslo")]
        public ActionResult<bool> SprawdzHaslo([FromBody] SprawdzHasloRequest request)
        {
            var uzytkownik = serwis.PobierzPoId(request.Id);
            if (uzytkownik == null) return NotFound("Użytkownik nie istnieje.");

            var wynik = uzytkownik.Haslo == request.Haslo;
            return Ok(wynik);
        }
    }

    public class SprawdzHasloRequest
    {
        public int Id { get; set; }
        public string Haslo { get; set; }
    }
}
