using Bmg.Contratacao.Application.UseCases.V1.ObterContratacao;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;
using Bmg.Contratacao.Domain.Interfaces;

namespace Bmg.Contratacao.UnitTests.Application.UseCases;

public class ObterContratacaoQueryHandlerTests
{
    private readonly Mock<IContratacaoRepository> _mockRepository;
    private readonly ObterContratacaoQueryHandler _handler;

    public ObterContratacaoQueryHandlerTests()
    {
        _mockRepository = new Mock<IContratacaoRepository>();
        _handler = new ObterContratacaoQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarContratacao_QuandoIdExiste()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var contratacao = new ContratacaoEntity(propostaId, 1500m, DateTime.Today.AddDays(1), DateTime.Today.AddYears(1));

        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(contratacao.Id);
        result.PropostaId.Should().Be(propostaId);
        result.ValorPremio.Should().Be(1500m);
        result.StatusContrato.Should().Be("Ativo");
        result.NumeroContrato.Should().Be(contratacao.NumeroContrato);

        _mockRepository.Verify(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarNull_QuandoIdNaoExiste()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContratacaoEntity?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        _mockRepository.Verify(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveChamarVerificarVencimento()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();

        // Criar contrato vencido
        var contratacao = new ContratacaoEntity(propostaId, 1000m, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(-1));

        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.StatusContrato.Should().Be("Vencido"); // Deve ter sido atualizado para vencido
        result.EstaVencido.Should().BeTrue();
        result.EstaVigente.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_DeveMapearPropriedadesCorretamente()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var dataInicio = DateTime.Today;
        var dataFim = DateTime.Today.AddYears(1);
        var contratacao = new ContratacaoEntity(propostaId, 2500.75m, dataInicio, dataFim);

        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(contratacao.Id);
        result.PropostaId.Should().Be(propostaId);
        result.ValorPremio.Should().Be(2500.75m);
        result.StatusContrato.Should().Be("Ativo");
        result.DataInicioVigencia.Should().Be(DateTime.Today);
        result.DataFimVigencia.Should().Be(DateTime.Today.AddYears(1));
        result.DataContratacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.NumeroContrato.Should().NotBeNullOrEmpty();
        result.EstaVigente.Should().BeTrue();
        result.EstaVencido.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_DeveRetornarContratacaoVigente_QuandoDentroVigencia()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var contratacao = new ContratacaoEntity(propostaId, 1000m, DateTime.Today, DateTime.Today.AddYears(1));

        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.EstaVigente.Should().BeTrue();
        result.EstaVencido.Should().BeFalse();
        result.StatusContrato.Should().Be("Ativo");
    }

    [Fact]
    public async Task Handle_DeveRetornarContratacaoVencida_QuandoForaVigencia()
    {
        // Arrange
        var contratacaoId = Guid.NewGuid();
        var propostaId = Guid.NewGuid();
        var contratacao = new ContratacaoEntity(propostaId, 1000m, DateTime.Today.AddDays(-365), DateTime.Today.AddDays(-1));

        var query = new ObterContratacaoQuery(contratacaoId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(contratacaoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacao);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.EstaVigente.Should().BeFalse();
        result.EstaVencido.Should().BeTrue();
        result.StatusContrato.Should().Be("Vencido");
    }
}