using Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;
using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;
using Bmg.Proposta.Domain.Interfaces;

namespace Bmg.Proposta.UnitTests.Application.UseCases;

public class AlterarStatusPropostaCommandHandlerTests
{
    private readonly Mock<IPropostaRepository> _mockRepository;
    private readonly AlterarStatusPropostaCommandHandler _handler;

    public AlterarStatusPropostaCommandHandlerTests()
    {
        _mockRepository = new Mock<IPropostaRepository>();
        _handler = new AlterarStatusPropostaCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_DeveAlterarStatusERetornarTrue_QuandoPropostaExiste()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida);
        var command = new AlterarStatusPropostaCommand
        {
            PropostaId = propostaId,
            NovoStatus = StatusProposta.Aprovada
        };

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        _mockRepository
            .Setup(r => r.AtualizarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        proposta.Status.Should().Be(StatusProposta.Aprovada);

        _mockRepository.Verify(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.AtualizarAsync(proposta, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveRetornarFalse_QuandoPropostaNaoExiste()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var command = new AlterarStatusPropostaCommand
        {
            PropostaId = propostaId,
            NovoStatus = StatusProposta.Aprovada
        };

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PropostaEntity?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();

        _mockRepository.Verify(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()), Times.Once);
        _mockRepository.Verify(r => r.AtualizarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(StatusProposta.Aprovada)]
    [InlineData(StatusProposta.Rejeitada)]
    public async Task Handle_DeveAlterarParaQualquerStatusValido(StatusProposta novoStatus)
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida);
        var command = new AlterarStatusPropostaCommand
        {
            PropostaId = propostaId,
            NovoStatus = novoStatus
        };

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        _mockRepository
            .Setup(r => r.AtualizarAsync(It.IsAny<PropostaEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        proposta.Status.Should().Be(novoStatus);

        _mockRepository.Verify(r => r.AtualizarAsync(proposta, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_DeveManterDataAtualizacao_QuandoAlteraStatus()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var proposta = new PropostaEntity("João Silva", "11144477735", 10000m, TipoSeguro.Vida);
        var dataAnterior = proposta.DataAtualizacao;

        var command = new AlterarStatusPropostaCommand
        {
            PropostaId = propostaId,
            NovoStatus = StatusProposta.Aprovada
        };

        _mockRepository
            .Setup(r => r.ObterPorIdAsync(propostaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(proposta);

        // Act
        await Task.Delay(10); // Pequeno delay para garantir diferença de tempo
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        proposta.DataAtualizacao.Should().BeAfter(dataAnterior);
    }
}