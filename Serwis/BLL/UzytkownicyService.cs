using IBLL;
using IDAL;
using Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DAL.DTOs;
using DAL.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;

namespace BLL
{
    public class UzytkownicyService : IUzytkownicyService
    {
        private readonly IUzytkownikRepository repo;
        private readonly IConfiguration configuration;

        public UzytkownicyService(IUzytkownikRepository repo, IConfiguration configuration)
        {
            this.repo = repo;
            this.configuration = configuration;
        }

        public async Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow() =>
            (await repo.PobierzWszystkich()).OrderBy(u => u.Nazwa);

        public async Task<int> PoliczUzytkownikow() => (await repo.PobierzWszystkich()).Count();

        public async Task<IEnumerable<Uzytkownik>> PobierzWszystkich() => (await repo.PobierzWszystkich()).ToList();

        public async Task<Uzytkownik?> PobierzPoId(int id)
        {
            var uzytkownik = await repo.PobierzPoId(id);
            return uzytkownik;
        }

        public async Task Dodaj(Uzytkownik uzytkownik)
        {
            var istniejacyUzytkownik = await repo.PobierzPoNazwie(uzytkownik.Nazwa);

            if (istniejacyUzytkownik != null) throw new BadRequestException("Uzytkownik o tej nazwie juz istnieje");
            
            await repo.Dodaj(uzytkownik);
            await repo.Zapisz();
        }

        public async Task Usun(int id)
        {
            await repo.Usun(id);
            await repo.Zapisz();
        }

        public async Task Aktualizuj(Uzytkownik uzytkownik)
        {
            await repo.Aktualizuj(uzytkownik);
            await repo.Zapisz();
        }

        public async Task<bool> SprawdzHaslo(int id, string haslo)
        {
            var uzytkownik = await repo.PobierzPoId(id);
            return uzytkownik != null && uzytkownik.Haslo == haslo;
        }
        
        public async Task<string> LoginAsync(LoginFormDTO loginFormDTO)
        {
            var username = loginFormDTO.Nazwa.Trim().ToLower();
            var password = loginFormDTO.Haslo;
            
            var user = await repo.PobierzPoNazwie(username);
            
            if (user == null) throw new NotFoundException("Uzytkownik nie istnieje");

            if (user.Nazwa == username && user.Haslo == password)
            {
                var jwtSettings = configuration.GetSection("JWT");
                var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

                Claim[] claims = [
                    new(ClaimTypes.NameIdentifier, user.UzytkownikId.ToString()),
                    new(ClaimTypes.Name, user.Nazwa),
                    new(ClaimTypes.Role, user.Rola.ToString())
                ];
            
                double tokenLifetime = double.Parse(jwtSettings["ExpiresInMinutes"]);

                var tokenDescriptor = new SecurityTokenDescriptor()
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(tokenLifetime),
                    Issuer = jwtSettings["Issuer"],
                    Audience = jwtSettings["Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }

            throw new BadRequestException("Podano niepoprawny Login lub Hasło.");
        }
    }
}