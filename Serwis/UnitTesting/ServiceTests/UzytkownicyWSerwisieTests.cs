using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;

public class Tests1
{
    public class Uzytkownik
    {
        public int UzytkownikId { get; set; }
        public required string Nazwa { get; set; }
    }

    public interface IUzytkownikRepository
    {
        IEnumerable<Uzytkownik> PobierzUzytkownikow();
    }

    public class UzytkownicyWSerwisie
    {
        private readonly IUzytkownikRepository _repository;

        public UzytkownicyWSerwisie(IUzytkownikRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
        {
            return _repository.PobierzUzytkownikow().OrderBy(u => u.Nazwa);
        }

        public int PoliczUzytkownikow()
        {
            return _repository.PobierzUzytkownikow().Count();
        }
    }

    public class UzytkownicyWSerwisieTests
    {
        [Fact]
        public void PobierzPosortowanychUzytkownikow()
        {
            var mockRepo = new Mock<IUzytkownikRepository>();
            var testUsers = new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Zofia" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Jan" }
            };
            mockRepo.Setup(r => r.PobierzUzytkownikow()).Returns(testUsers);
            var service = new UzytkownicyWSerwisie(mockRepo.Object);

            var sortedUsers = service.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Equal(3, sortedUsers.Count);
            Assert.Equal("Anna", sortedUsers[0].Nazwa);
            Assert.Equal("Jan", sortedUsers[1].Nazwa);
            Assert.Equal("Zofia", sortedUsers[2].Nazwa);
        }

        [Fact]
        public void PoliczUzytkownikow()
        {
            var mockRepo = new Mock<IUzytkownikRepository>();
            mockRepo.Setup(r => r.PobierzUzytkownikow()).Returns(new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Jan" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Zofia" }
            });
            var service = new UzytkownicyWSerwisie(mockRepo.Object);
            int count = service.PoliczUzytkownikow();
            Assert.Equal(3, count);
        }
    }
}