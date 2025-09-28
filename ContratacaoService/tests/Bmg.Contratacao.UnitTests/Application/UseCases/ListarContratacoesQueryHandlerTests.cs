using Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;
using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;
using Bmg.Contratacao.Domain.Interfaces;

namespace Bmg.Contratacao.UnitTests.Application.UseCases;

public class ListarContratacoesQueryHandlerTests
{
    private readonly Mock<IContratacaoRepository> _mockRepository;
    private readonly ListarContratacoesQueryHandler _handler;

    public ListarContratacoesQueryHandlerTests()
    {
        _mockRepository = new Mock<IContratacaoRepository>();
        _handler = new ListarContratacoesQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarTodasContratacoes_QuandoNaoHaFiltros()
    {
        // Arrange
        var contratacoes = new List<ContratacaoEntity>
        {
            new ContratacaoEntity(Guid.NewGuid(), 1000m, DateTime.Today, DateTime.Today.AddYears(1)),
            new ContratacaoEntity(Guid.NewGuid(), 2000m, DateTime.Today, DateTime.Today.AddYears(1))
        };

        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.First().ValorPremio.Should().Be(1000m);
        result.Last().ValorPremio.Should().Be(2000m);

        _mockRepository.Verify(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarContratacoesPorStatus_QuandoStatusFornecido()
    {
        // Arrange
        var contratacoes = new List<ContratacaoEntity>
        {
            new ContratacaoEntity(Guid.NewGuid(), 1000m, DateTime.Today, DateTime.Today.AddYears(1))
        };

        var query = new ListarContratacoesQuery
        {
            Status = 1, // Ativo
            PropostaId = null
        };

        _mockRepository
            .Setup(r => r.ObterPorStatusAsync(StatusContrato.Ativo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().StatusContrato.Should().Be("1");

        _mockRepository.Verify(r => r.ObterPorStatusAsync(StatusContrato.Ativo, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarContratacoesPorPropostaId_QuandoPropostaIdFornecido()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var contratacoes = new List<ContratacaoEntity>
        {
            new ContratacaoEntity(propostaId, 1500m, DateTime.Today, DateTime.Today.AddYears(1))
        };

        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = propostaId
        };

        _mockRepository
            .Setup(r => r.ObterPorPropostaIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().PropostaId.Should().Be(propostaId);
        result.First().ValorPremio.Should().Be(1500m);

        _mockRepository.Verify(r => r.ObterPorPropostaIdAsync(propostaId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(1, StatusContrato.Ativo)]
    [InlineData(2, StatusContrato.Cancelado)]
    [InlineData(3, StatusContrato.Suspenso)]
    [InlineData(4, StatusContrato.Vencido)]
    public async Task Handle_DeveConverterStatusCorretamente(int statusInput, StatusContrato statusEsperado)
    {
        // Arrange
        var contratacoes = new List<ContratacaoEntity>
        {
            new ContratacaoEntity(Guid.NewGuid(), 1000m, DateTime.Today, DateTime.Today.AddYears(1))
        };

        var query = new ListarContratacoesQuery
        {
            Status = statusInput,
            PropostaId = null
        };

        _mockRepository
            .Setup(r => r.ObterPorStatusAsync(statusEsperado, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        _mockRepository.Verify(r => r.ObterPorStatusAsync(statusEsperado, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveLancarExcecao_QuandoStatusInvalido()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = 99, // Status inválido
            PropostaId = null
        };

        // Act & Assert
        var act = () => _handler.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Status inválido: 99. Valores aceitos: 1 (Ativo), 2 (Cancelado), 3 (Suspenso), 4 (Vencido)");

        _mockRepository.Verify(r => r.ObterPorStatusAsync(It.IsAny<StatusContrato>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeveRetornarListaVazia_QuandoNaoHaContratacoes()
    {
        // Arrange
        var contratacoes = new List<ContratacaoEntity>();

        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_DeveMapearPropriedadesCorretamente()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var contratacao = new ContratacaoEntity(propostaId, 2500.75m, DateTime.Today, DateTime.Today.AddYears(2));
        var contratacoes = new List<ContratacaoEntity> { contratacao };

        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(contratacoes);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var response = result.First();
        response.Id.Should().Be(contratacao.Id);
        response.PropostaId.Should().Be(propostaId);
        response.ValorPremio.Should().Be(2500.75m);
        response.NumeroContrato.Should().Be(contratacao.NumeroContrato);
        response.StatusContrato.Should().Be("1"); // Ativo
        response.DataInicioVigencia.Should().Be(DateTime.Today);
        response.DataFimVigencia.Should().Be(DateTime.Today.AddYears(2));
        response.EstaVigente.Should().BeTrue();
        response.EstaVencido.Should().BeFalse();
    }
}