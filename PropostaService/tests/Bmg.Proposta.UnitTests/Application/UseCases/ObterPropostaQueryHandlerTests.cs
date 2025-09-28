using Bmg.Proposta.Application.UseCases.V1.ObterProposta;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;

namespace Bmg.Proposta.UnitTests.Application.UseCases;

public class ObterPropostaQueryHandlerTests
{
    private readonly Mock<IPropostaRepository> _mockRepository;
    private readonly ObterPropostaQueryHandler _handler;

    public ObterPropostaQueryHandlerTests()
    {
        _mockRepository = new Mock<IPropostaRepository>();
        _handler = new ObterPropostaQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarProposta_QuandoIdExiste()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("João Silva", "11144477735", 15000m, TipoSeguro.Auto);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(proposta.Id);
        result.NomeSegurado.Should().Be("João Silva");
        result.CpfSegurado.Should().Be("11144477735");
        result.ValorSeguro.Should().Be(15000m);
        result.TipoSeguro.Should().Be("Auto");
        result.Status.Should().Be("EmAnalise");

        _mockRepository.Verify(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarNull_QuandoIdNaoExiste()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PropostaEntity?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        _mockRepository.Verify(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(TipoSeguro.Vida, "Vida")]
    [InlineData(TipoSeguro.Auto, "Auto")]
    [InlineData(TipoSeguro.Residencial, "Residencial")]
    [InlineData(TipoSeguro.Empresarial, "Empresarial")]
    [InlineData(TipoSeguro.Viagem, "Viagem")]
    public async Task Handle_DeveMapearTipoSeguroCorretamente(TipoSeguro tipoSeguro, string tipoEsperado)
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("Maria Silva", "11144477735", 20000m, tipoSeguro);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.TipoSeguro.Should().Be(tipoEsperado);
    }

    [Theory]
    [InlineData(StatusProposta.EmAnalise, "EmAnalise")]
    [InlineData(StatusProposta.Aprovada, "Aprovada")]
    [InlineData(StatusProposta.Rejeitada, "Rejeitada")]
    public async Task Handle_DeveMapearStatusCorretamente(StatusProposta status, string statusEsperado)
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("José Silva", "11144477735", 10000m, TipoSeguro.Vida);
        proposta.AlterarStatus(status);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(statusEsperado);
    }

    [Fact]
    public async Task Handle_DeveMapearPropriedadesCorretamente()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("Ana Beatriz", "11144477735", 35000.75m, TipoSeguro.Residencial);
        proposta.AlterarStatus(StatusProposta.Aprovada);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(proposta.Id);
        result.NomeSegurado.Should().Be("Ana Beatriz");
        result.CpfSegurado.Should().Be("11144477735");
        result.ValorSeguro.Should().Be(35000.75m);
        result.TipoSeguro.Should().Be("Residencial");
        result.Status.Should().Be("Aprovada");
        result.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_DeveRetornarPropostaComStatusInicial_QuandoRecemCriada()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("Carlos Silva", "11144477735", 50000m, TipoSeguro.Empresarial);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be("EmAnalise");
        result.TipoSeguro.Should().Be("Empresarial");
        result.ValorSeguro.Should().Be(50000m);
    }

    [Fact]
    public async Task Handle_DeveManterConsistenciaEntreDatasDeAtualizacao()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("Fernanda Costa", "11144477735", 12000m, TipoSeguro.Viagem);

        var query = new ObterPropostaQuery(propostaId);

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.DataCriacao.Should().BeBefore(DateTime.UtcNow.AddSeconds(1));
        result.DataAtualizacao.Should().BeBefore(DateTime.UtcNow.AddSeconds(1));
        result.DataCriacao.Should().BeCloseTo(result.DataAtualizacao, TimeSpan.FromSeconds(1));
    }
}