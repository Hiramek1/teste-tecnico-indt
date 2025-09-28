using Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Interfaces;

namespace Bmg.Contratacao.UnitTests.Application.UseCases;

public class CriarContratacaoCommandHandlerTests
{
    private readonly Mock<IContratacaoRepository> _mockContratacaoRepository;
    private readonly Mock<IPropostaServiceClient> _mockPropostaServiceClient;
    private readonly CriarContratacaoCommandHandler _handler;

    public CriarContratacaoCommandHandlerTests()
    {
        _mockContratacaoRepository = new Mock<IContratacaoRepository>();
        _mockPropostaServiceClient = new Mock<IPropostaServiceClient>();
        _handler = new CriarContratacaoCommandHandler(
            _mockContratacaoRepository.Object,
            _mockPropostaServiceClient.Object);
    }

    [Fact]
    public async Task Handle_DeveAdicionarContratacaoERetornarDto()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var command = new CriarContratacaoCommand
        {
            PropostaId = propostaId,
            ValorPremio = 500.00m,
            DataInicioVigencia = DateTime.UtcNow.AddDays(1),
            DataFimVigencia = DateTime.UtcNow.AddYears(1)
        };

        _mockPropostaServiceClient
            .Setup(c => c.PropostaEstaAprovadaAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _mockContratacaoRepository
            .Setup(r => r.ExisteContratacaoParaPropostaAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mockContratacaoRepository
            .Setup(r => r.AdicionarAsync(It.IsAny<ContratacaoEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContratacaoEntity c, CancellationToken ct) => c);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PropostaId.Should().Be(propostaId);
        result.ValorPremio.Should().Be(500.00m);
        result.StatusContrato.Should().Be("Ativo");
        result.Id.Should().NotBeEmpty();
        result.NumeroContrato.Should().NotBeNullOrEmpty();

        _mockContratacaoRepository.Verify(r => r.AdicionarAsync(It.IsAny<ContratacaoEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoPropostaNaoAprovada()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var command = new CriarContratacaoCommand
        {
            PropostaId = propostaId,
            ValorPremio = 500.00m,
            DataInicioVigencia = DateTime.UtcNow.AddDays(1),
            DataFimVigencia = DateTime.UtcNow.AddYears(1)
        };

        _mockPropostaServiceClient
            .Setup(c => c.PropostaEstaAprovadaAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        var act = () => _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Apenas propostas aprovadas podem ser contratadas");

        _mockContratacaoRepository.Verify(r => r.AdicionarAsync(It.IsAny<ContratacaoEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoJaExisteContratacao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var command = new CriarContratacaoCommand
        {
            PropostaId = propostaId,
            ValorPremio = 500.00m,
            DataInicioVigencia = DateTime.UtcNow.AddDays(1),
            DataFimVigencia = DateTime.UtcNow.AddYears(1)
        };

        _mockPropostaServiceClient
            .Setup(c => c.PropostaEstaAprovadaAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _mockContratacaoRepository
            .Setup(r => r.ExisteContratacaoParaPropostaAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        var act = () => _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Já existe uma contratação para esta proposta");

        _mockContratacaoRepository.Verify(r => r.AdicionarAsync(It.IsAny<ContratacaoEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}