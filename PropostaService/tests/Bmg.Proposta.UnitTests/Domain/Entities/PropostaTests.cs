using Bmg.Proposta.Domain.Entities;
using Bmg.Proposta.Domain.Enums;

namespace Bmg.Proposta.UnitTests.Domain.Entities;

public class PropostaTests
{
    [Fact]
    public void Proposta_DeveSerCriadaComStatusEmAnalise()
    {
        // Arrange & Act
        var proposta = new PropostaEntity(
            "João Silva",
            "12345678901",
            10000m,
            TipoSeguro.Vida);

        // Assert
        proposta.Id.Should().NotBeEmpty();
        proposta.NomeSegurado.Should().Be("João Silva");
        proposta.CpfSegurado.Should().Be("12345678901");
        proposta.ValorSeguro.Should().Be(10000m);
        proposta.TipoSeguro.Should().Be(TipoSeguro.Vida);
        proposta.Status.Should().Be(StatusProposta.EmAnalise);
        proposta.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        proposta.DataAtualizacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }


    [Fact]
    public void AlterarStatus_DevePermitirMudancaDeEmAnaliseParaAprovada()
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);
        var dataAnterior = proposta.DataAtualizacao;

        // Act
        Thread.Sleep(1); // Garantir diferença de tempo
        proposta.AlterarStatus(StatusProposta.Aprovada);

        // Assert
        proposta.Status.Should().Be(StatusProposta.Aprovada);
        proposta.DataAtualizacao.Should().BeAfter(dataAnterior);
    }

    [Fact]
    public void AlterarStatus_DevePermitirMudancaDeEmAnaliseParaRejeitada()
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);

        // Act
        proposta.AlterarStatus(StatusProposta.Rejeitada);

        // Assert
        proposta.Status.Should().Be(StatusProposta.Rejeitada);
    }

    [Fact]
    public void AlterarStatus_DeveLancarExcecao_QuandoMudancaInvalida()
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);
        proposta.AlterarStatus(StatusProposta.Aprovada);

        // Act & Assert
        var act = () => proposta.AlterarStatus(StatusProposta.EmAnalise);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AlterarStatus_NaoDeveAlterarNada_QuandoStatusIgual()
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);
        var dataAnterior = proposta.DataAtualizacao;

        // Act
        Thread.Sleep(1);
        proposta.AlterarStatus(StatusProposta.EmAnalise);

        // Assert
        proposta.Status.Should().Be(StatusProposta.EmAnalise);
        proposta.DataAtualizacao.Should().Be(dataAnterior);
    }

    [Fact]
    public void PodeSerContratada_DeveRetornarTrue_QuandoAprovada()
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);
        proposta.AlterarStatus(StatusProposta.Aprovada);

        // Act & Assert
        proposta.PodeSerContratada().Should().BeTrue();
    }

    [Theory]
    [InlineData(StatusProposta.EmAnalise)]
    [InlineData(StatusProposta.Rejeitada)]
    public void PodeSerContratada_DeveRetornarFalse_QuandoNaoAprovada(StatusProposta status)
    {
        // Arrange
        var proposta = new PropostaEntity("João Silva", "12345678901", 10000m, TipoSeguro.Vida);
        if (status != StatusProposta.EmAnalise)
            proposta.AlterarStatus(status);

        // Act & Assert
        proposta.PodeSerContratada().Should().BeFalse();
    }
}