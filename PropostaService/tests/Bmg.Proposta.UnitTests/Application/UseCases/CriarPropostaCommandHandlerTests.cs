using Bmg.Proposta.Application.UseCases.V1.CriarProposta;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;

namespace Bmg.Proposta.UnitTests.Application.UseCases;

public class CriarPropostaCommandHandlerTests
{
    private readonly Mock<IPropostaRepository> _mockRepository;
    private readonly CriarPropostaCommandHandler _handler;

    public CriarPropostaCommandHandlerTests()
    {
        _mockRepository = new Mock<IPropostaRepository>();
        _handler = new CriarPropostaCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveAdicionarPropostaERetornarDto()
    {
        // Arrange
        var command = new CriarPropostaCommand
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 10000m,
            TipoSeguro = 1
        };

        _mockRepository
            .Setup(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PropostaEntity p, CancellationToken ct) => p);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.NomeSegurado.Should().Be("João Silva");
        result.CpfSegurado.Should().Be("11144477735");
        result.ValorSeguro.Should().Be(10000m);
        result.TipoSeguro.Should().Be("Vida");
        result.Status.Should().Be("EmAnalise");
        result.Id.Should().NotBeEmpty();

        _mockRepository.Verify(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DevePermitirTipoSeguroValido()
    {
        // Arrange
        var command = new CriarPropostaCommand
        {
            NomeSegurado = "Maria Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 25000m,
            TipoSeguro = 2
        };

        _mockRepository
            .Setup(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PropostaEntity p, CancellationToken ct) => p);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.NomeSegurado.Should().Be("Maria Silva");
        result.TipoSeguro.Should().Be("Auto");

        _mockRepository.Verify(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

}