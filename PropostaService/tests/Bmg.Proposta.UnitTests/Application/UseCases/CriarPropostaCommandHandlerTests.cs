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
            CpfSegurado = "12345678901",
            ValorSeguro = 10000m,
            TipoSeguro = "Vida"
        };

        _mockRepository
            .Setup(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PropostaEntity p, CancellationToken ct) => p);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.NomeSegurado.Should().Be("João Silva");
        result.CpfSegurado.Should().Be("12345678901");
        result.ValorSeguro.Should().Be(10000m);
        result.TipoSeguro.Should().Be("Vida");
        result.Status.Should().Be("EmAnalise");
        result.Id.Should().NotBeEmpty();

        _mockRepository.Verify(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoTipoSeguroInvalido()
    {
        // Arrange
        var command = new CriarPropostaCommand
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "12345678901",
            ValorSeguro = 10000m,
            TipoSeguro = "TipoInválido"
        };

        // Act & Assert
        var act = () => _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Tipo de seguro inválido: TipoInválido");

        _mockRepository.Verify(r => r.AdicionarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

}