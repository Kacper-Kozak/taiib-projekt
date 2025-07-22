using IBLL;
using Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API.DTO;
using DAL.DTOs;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UzytkownicyController : ControllerBase
    {
        private readonly IUzytkownicyService uzytkownicyService;

        public UzytkownicyController(IUzytkownicyService uzytkownicyService)
        {
            this.uzytkownicyService = uzytkownicyService;
        }

        // GET: api/uzytkownicy
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Uzytkownik>>> GetWszyscy()
        {
            var uzytkownicy = await uzytkownicyService.PobierzPosortowanychUzytkownikow();
            return Ok(uzytkownicy);
        }

        // GET: api/uzytkownicy/liczba
        [HttpGet("liczba")]
        public async Task<ActionResult<int>> GetLiczbaUzytkownikow()
        {
            int liczba = await uzytkownicyService.PoliczUzytkownikow();
            return Ok(liczba);
        }

        // GET: api/uzytkownicy/wszyscy
        [HttpGet("wszyscy")]
        public async Task<ActionResult<IEnumerable<Uzytkownik>>> GetWszyscyBezSortowania()
        {
            var uzytkownicy = await uzytkownicyService.PobierzWszystkich();
            return Ok(uzytkownicy);
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginFormDTO form)
        {
            var token = await uzytkownicyService.LoginAsync(form);
            return Ok(new { token });
        }

        // GET: api/uzytkownicy/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Uzytkownik>> GetPoId(int id)
        {
            var uzytkownik = await uzytkownicyService.PobierzPoId(id);
            if (uzytkownik == null) return NotFound();
            return Ok(uzytkownik);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Uzytkownik> Dodaj([FromBody] UzytkownikDTO uzytkownikDto)
        {
            var uzytkownik = new Uzytkownik
            {
                Nazwa = uzytkownikDto.Nazwa,
                Haslo = uzytkownikDto.Haslo,
                Rola = RolaUzytkownika.Klient
            };

            uzytkownicyService.Dodaj(uzytkownik);
            return CreatedAtAction(nameof(GetPoId), new { id = uzytkownik.UzytkownikId }, uzytkownik);
        }

        // PUT: api/uzytkownicy/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Aktualizuj(int id, [FromBody] UzytkownikDTO uzytkownikDto)
        {
            var existingUser = await uzytkownicyService.PobierzPoId(id);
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

            uzytkownicyService.Aktualizuj(existingUser);
            return NoContent();
        }


        // DELETE: api/uzytkownicy/5
        [HttpDelete("{id}")]
        public IActionResult Usun(int id)
        {
            uzytkownicyService.Usun(id);
            return NoContent();
        }

        // POST: api/uzytkownicy/sprawdzhaslo
        [HttpPost("sprawdzhaslo")]
        public async Task<ActionResult<bool>> SprawdzHaslo([FromBody] SprawdzHasloRequest request)
        {
            var uzytkownik = await uzytkownicyService.PobierzPoId(request.Id);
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
