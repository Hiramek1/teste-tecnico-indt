using Bmg.Contratacao.Domain.Entities;
using Bmg.Contratacao.Domain.Enums;

namespace Bmg.Contratacao.UnitTests.Domain.Entities;

public class ContratacaoTests
{
    [Fact]
    public void Contratacao_DeveSerCriadaComStatusAtivo()
    {
        // Arrange
        var propostaId = Guid.NewGuid();
        var dataInicio = DateTime.UtcNow.AddDays(1);
        var dataFim = DateTime.UtcNow.AddYears(1);

        // Act
        var contratacao = new ContratacaoEntity(propostaId, 500.00m, dataInicio, dataFim);

        // Assert
        contratacao.Id.Should().NotBeEmpty();
        contratacao.PropostaId.Should().Be(propostaId);
        contratacao.ValorPremio.Should().Be(500.00m);
        contratacao.StatusContrato.Should().Be(StatusContrato.Ativo);
        contratacao.DataInicioVigencia.Should().Be(dataInicio);
        contratacao.DataFimVigencia.Should().Be(dataFim);
        contratacao.NumeroContrato.Should().NotBeNullOrEmpty();
        contratacao.DataContratacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }


    [Fact]
    public void CancelarContrato_DeveAlterarStatusParaCancelado()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddYears(1));

        // Act
        contratacao.CancelarContrato();

        // Assert
        contratacao.StatusContrato.Should().Be(StatusContrato.Cancelado);
    }

    [Fact]
    public void CancelarContrato_DeveLancarExcecao_QuandoJaCancelado()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddYears(1));
        contratacao.CancelarContrato();

        // Act & Assert
        var act = () => contratacao.CancelarContrato();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Contrato já está cancelado");
    }

    [Fact]
    public void SuspenderContrato_DeveAlterarStatusParaSuspenso()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddYears(1));

        // Act
        contratacao.SuspenderContrato();

        // Assert
        contratacao.StatusContrato.Should().Be(StatusContrato.Suspenso);
    }

    [Fact]
    public void ReativarContrato_DeveAlterarStatusParaAtivo()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddYears(1));
        contratacao.SuspenderContrato();

        // Act
        contratacao.ReativarContrato();

        // Assert
        contratacao.StatusContrato.Should().Be(StatusContrato.Ativo);
    }

    [Fact]
    public void EstaVigente_DeveRetornarTrue_QuandoAtivoEDentroVigencia()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.Date,
            DateTime.UtcNow.AddYears(1));

        // Act & Assert
        contratacao.EstaVigente().Should().BeTrue();
    }

    [Fact]
    public void EstaVigente_DeveRetornarFalse_QuandoSuspenso()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.Date,
            DateTime.UtcNow.AddYears(1));
        contratacao.SuspenderContrato();

        // Act & Assert
        contratacao.EstaVigente().Should().BeFalse();
    }

    [Fact]
    public void EstaVencido_DeveRetornarTrue_QuandoDataFimPassou()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(-1));

        // Act & Assert
        contratacao.EstaVencido().Should().BeTrue();
    }

    [Fact]
    public void VerificarVencimento_DeveAlterarStatusParaVencido_QuandoVencido()
    {
        // Arrange
        var contratacao = new ContratacaoEntity(
            Guid.NewGuid(),
            500.00m,
            DateTime.UtcNow.AddDays(-10),
            DateTime.UtcNow.AddDays(-1));

        // Act
        contratacao.VerificarVencimento();

        // Assert
        contratacao.StatusContrato.Should().Be(StatusContrato.Vencido);
    }
}