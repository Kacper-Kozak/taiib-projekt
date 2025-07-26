using API.Controllers;
using API.DTO;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnitTesting.ControllerTests
{
    public class ZleceniaControllerTests
    {
        private readonly Mock<IZleceniaService> _mockZleceniaService;
        private readonly Mock<IUzytkownicyService> _mockUzytkownicyService;
        private readonly ZleceniaController _controller;

        public ZleceniaControllerTests()
        {
            _mockZleceniaService = new Mock<IZleceniaService>();
            _mockUzytkownicyService = new Mock<IUzytkownicyService>();
            _controller = new ZleceniaController(_mockZleceniaService.Object, _mockUzytkownicyService.Object);
        }

        [Fact]
        public async Task GetWszystkie_ReturnsOkWithZlecenia()
        {
            _mockZleceniaService.Setup(s => s.PobierzPosortowaneZlecenia())
                .ReturnsAsync(new List<Zlecenie> { new Zlecenie { ZlecenieId = 1 } });

            var result = await _controller.GetWszystkie();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsAssignableFrom<IEnumerable<Zlecenie>>(ok.Value);
        }

        [Fact]
        public async Task GetPoId_ReturnsNotFound_WhenNotExists()
        {
            _mockZleceniaService.Setup(s => s.PobierzZleceniePoId(1))
                .ReturnsAsync((Zlecenie)null);

            var result = await _controller.GetPoId(1);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetPoId_ReturnsOk_WhenExists()
        {
            _mockZleceniaService.Setup(s => s.PobierzZleceniePoId(1))
                .ReturnsAsync(new Zlecenie { ZlecenieId = 1 });

            var result = await _controller.GetPoId(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.IsType<Zlecenie>(ok.Value);
        }

        [Fact]
        public async Task GetLiczbaZlecen_ReturnsInt()
        {
            _mockZleceniaService.Setup(s => s.PoliczZlecenia())
                .ReturnsAsync(5);

            var result = await _controller.GetLiczbaZlecen();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(5, ok.Value);
        }

        [Fact]
        public async Task GetZleceniaWgStatusu_ReturnsFilteredZlecenia()
        {
            _mockZleceniaService.Setup(s => s.PobierzZleceniaWgStatusu(StatusZlecenia.Nowe))
                .ReturnsAsync(new List<Zlecenie>());

            var result = await _controller.GetZleceniaWgStatusu(StatusZlecenia.Nowe);

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetZleceniaUzytkownika_ReturnsZlecenia()
        {
            _mockZleceniaService.Setup(s => s.PobierzZleceniaUzytkownika(1, true))
                .ReturnsAsync(new List<Zlecenie>());

            var result = await _controller.GetZleceniaUzytkownika(1, true);

            Assert.IsType<OkObjectResult>(result.Result);
        }

        [Fact]
        public async Task DodajZlecenie_ReturnsBadRequest_IfNull()
        {
            var result = await _controller.DodajZlecenie(null);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Zlecenie nie może być puste", badRequest.Value);
        }

        [Fact]
        public async Task DodajZlecenie_ReturnsNotFound_IfZleceniodawcaNotFound()
        {
            var dto = new ZleceniePostDTO { ZleceniodawcaId = 999 };
            _mockUzytkownicyService.Setup(u => u.PobierzPoId(dto.ZleceniodawcaId))
                .ReturnsAsync((Uzytkownik)null);

            var result = await _controller.DodajZlecenie(dto);

            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal("Zleceniodawca o takim id nie istnieje", notFound.Value);
        }

        [Fact]
        public async Task DodajZlecenie_ReturnsCreated_WhenValid()
        {
            var dto = new ZleceniePostDTO
            {
                Opis = "Test",
                Status = StatusZlecenia.Nowe,
                ZleceniodawcaId = 1
            };

            _mockUzytkownicyService.Setup(u => u.PobierzPoId(dto.ZleceniodawcaId))
                .ReturnsAsync(new Uzytkownik { UzytkownikId = 1 });

            _mockZleceniaService.Setup(z => z.Dodaj(It.IsAny<Zlecenie>()))
                .Returns(Task.CompletedTask);

            var result = await _controller.DodajZlecenie(dto);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.IsType<Zlecenie>(created.Value);
        }

        [Fact]
        public async Task AktualizujZlecenie_ReturnsBadRequest_IfNull()
        {
            var result = await _controller.AktualizujZlecenie(1, null);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Zlecenie nie może być puste", badRequest.Value);
        }

        [Fact]
        public async Task AktualizujZlecenie_ReturnsNotFound_IfZlecenieNotFound()
        {
            _mockZleceniaService.Setup(z => z.PobierzZleceniePoId(1))
                .ReturnsAsync((Zlecenie)null);

            var result = await _controller.AktualizujZlecenie(1, new ZleceniePutDTO());

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Zlecenie o takim id nie istnieje", notFound.Value);
        }

        [Fact]
        public async Task AktualizujZlecenie_ReturnsNoContent_WhenValid()
        {
            var dto = new ZleceniePutDTO
            {
                Opis = "Aktualizacja",
                Status = StatusZlecenia.Zakonczone,
                ZleceniodawcaId = 1,
                WykonawcaId = 2
            };

            _mockZleceniaService.Setup(z => z.PobierzZleceniePoId(1))
                .ReturnsAsync(new Zlecenie());

            _mockUzytkownicyService.Setup(u => u.PobierzPoId(1))
                .ReturnsAsync(new Uzytkownik());

            _mockUzytkownicyService.Setup(u => u.PobierzPoId(2))
                .ReturnsAsync(new Uzytkownik());

            var result = await _controller.AktualizujZlecenie(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UsunZlecenie_ReturnsNotFound_WhenNotExists()
        {
            _mockZleceniaService.Setup(z => z.PobierzZleceniePoId(1))
                .ReturnsAsync((Zlecenie)null);

            var result = await _controller.UsunZlecenie(1);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Zlecenie o takim id nie istnieje", notFound.Value);
        }

        [Fact]
        public async Task UsunZlecenie_ReturnsNoContent_WhenExists()
        {
            _mockZleceniaService.Setup(z => z.PobierzZleceniePoId(1))
                .ReturnsAsync(new Zlecenie());

            _mockZleceniaService.Setup(z => z.Usun(1))
                .Returns(Task.CompletedTask);

            var result = await _controller.UsunZlecenie(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}