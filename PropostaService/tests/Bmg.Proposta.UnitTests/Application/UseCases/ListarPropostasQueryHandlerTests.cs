using Bmg.Proposta.Application.UseCases.V1.ListarPropostas;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;

namespace Bmg.Proposta.UnitTests.Application.UseCases;

public class ListarPropostasQueryHandlerTests
{
    private readonly Mock<IPropostaRepository> _mockRepository;
    private readonly ListarPropostasQueryHandler _handler;

    public ListarPropostasQueryHandlerTests()
    {
        _mockRepository = new Mock<IPropostaRepository>();
        _handler = new ListarPropostasQueryHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveRetornarTodasPropostas_QuandoNaoHaFiltros()
    {
        // Arrange
        var propostas = new List<PropostaEntity>
        {
            new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida),
            new PropostaEntity("Maria Silva", "11144477735", 20000m, TipoSeguro.Auto)
        };

        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = string.Empty
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.First().NomeSegurado.Should().Be("João Silva");
        result.Last().NomeSegurado.Should().Be("Maria Silva");

        _mockRepository.Verify(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarPropostasPorStatus_QuandoStatusFornecido()
    {
        // Arrange
        var propostas = new List<PropostaEntity>
        {
            new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida)
        };
        propostas.First().AlterarStatus(StatusProposta.Aprovada);

        var query = new ListarPropostasQuery
        {
            Status = 2, // Aprovada
            CpfSegurado = string.Empty
        };

        _mockRepository
            .Setup(r => r.ObterPorStatusAsync(StatusProposta.Aprovada, It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().Status.Should().Be("2");

        _mockRepository.Verify(r => r.ObterPorStatusAsync(StatusProposta.Aprovada, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarPropostasPorCpf_QuandoCpfFornecido()
    {
        // Arrange
        var cpf = "11144477735";
        var propostas = new List<PropostaEntity>
        {
            new PropostaEntity("João Silva", cpf, 15000m, TipoSeguro.Residencial)
        };

        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = cpf
        };

        _mockRepository
            .Setup(r => r.ObterPorCpfAsync(cpf, It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result.First().CpfSegurado.Should().Be(cpf);
        result.First().ValorSeguro.Should().Be(15000m);

        _mockRepository.Verify(r => r.ObterPorCpfAsync(cpf, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(1, StatusProposta.EmAnalise)]
    [InlineData(2, StatusProposta.Aprovada)]
    [InlineData(3, StatusProposta.Rejeitada)]
    public async Task Handle_DeveConverterStatusCorretamente(int statusInput, StatusProposta statusEsperado)
    {
        // Arrange
        var propostas = new List<PropostaEntity>
        {
            new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida)
        };

        var query = new ListarPropostasQuery
        {
            Status = statusInput,
            CpfSegurado = string.Empty
        };

        _mockRepository
            .Setup(r => r.ObterPorStatusAsync(statusEsperado, It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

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
        var query = new ListarPropostasQuery
        {
            Status = 99, // Status inválido
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var act = () => _handler.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Status inválido: 99. Valores aceitos: 1 (EmAnalise), 2 (Aprovada), 3 (Rejeitada)");

        _mockRepository.Verify(r => r.ObterPorStatusAsync(It.IsAny<StatusProposta>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_DeveRetornarListaVazia_QuandoNaoHaPropostas()
    {
        // Arrange
        var propostas = new List<PropostaEntity>();

        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = string.Empty
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_DeveMapearPropriedadesCorretamente()
    {
        // Arrange
        var proposta = new PropostaEntity("Maria João", "11144477735", 25000.50m, TipoSeguro.Empresarial);
        proposta.AlterarStatus(StatusProposta.Aprovada);
        var propostas = new List<PropostaEntity> { proposta };

        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = string.Empty
        };

        _mockRepository
            .Setup(r => r.ObterTodosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var response = result.First();
        response.Id.Should().Be(proposta.Id);
        response.NomeSegurado.Should().Be("Maria João");
        response.CpfSegurado.Should().Be("11144477735");
        response.ValorSeguro.Should().Be(25000.50m);
        response.TipoSeguro.Should().Be("Empresarial");
        response.Status.Should().Be("2"); // Aprovada
        response.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        response.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_DevePriorizarFiltroPorStatus_QuandoAmbosStatusECpfFornecidos()
    {
        // Arrange
        var propostas = new List<PropostaEntity>
        {
            new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida)
        };

        var query = new ListarPropostasQuery
        {
            Status = 1, // EmAnalise
            CpfSegurado = "11144477735"
        };

        _mockRepository
            .Setup(r => r.ObterPorStatusAsync(StatusProposta.EmAnalise, It.IsAny<CancellationToken>()))
            .ReturnsAsync(propostas);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);

        // Deve ter chamado apenas o método de busca por status
        _mockRepository.Verify(r => r.ObterPorStatusAsync(StatusProposta.EmAnalise, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.ObterPorCpfAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}