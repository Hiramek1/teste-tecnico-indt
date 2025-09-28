using Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;
using FluentValidation.TestHelper;

namespace Bmg.Contratacao.UnitTests.Application.Validators;

public class CriarContratacaoRequestValidatorTests
{
    private readonly CriarContratacaoRequestValidator _validator;

    public CriarContratacaoRequestValidatorTests()
    {
        _validator = new CriarContratacaoRequestValidator();
    }

    [Fact]
    public void Should_Have_Error_When_PropostaId_Is_Empty()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.Empty,
            ValorPremio = 1000m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.PropostaId)
            .WithErrorMessage("ID da proposta é obrigatório");
    }

    [Fact]
    public void Should_Have_Error_When_ValorPremio_Is_Zero()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 0m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ValorPremio)
            .WithErrorMessage("Valor do prêmio deve ser maior que zero");
    }

    [Fact]
    public void Should_Have_Error_When_ValorPremio_Is_Negative()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = -100m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ValorPremio)
            .WithErrorMessage("Valor do prêmio deve ser maior que zero");
    }

    [Fact]
    public void Should_Have_Error_When_DataInicioVigencia_Is_Empty()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = default(DateTime),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.DataInicioVigencia)
            .WithErrorMessage("Data de início da vigência é obrigatória");
    }

    [Fact]
    public void Should_Have_Error_When_DataInicioVigencia_Is_In_Past()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = DateTime.Today.AddDays(-1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.DataInicioVigencia)
            .WithErrorMessage("Data de início da vigência não pode ser anterior à data atual");
    }

    [Fact]
    public void Should_Have_Error_When_DataFimVigencia_Is_Empty()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = default(DateTime)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.DataFimVigencia)
            .WithErrorMessage("Data de fim da vigência é obrigatória");
    }

    [Fact]
    public void Should_Have_Error_When_DataFimVigencia_Is_Before_DataInicio()
    {
        // Arrange
        var dataInicio = DateTime.Today.AddDays(10);
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = dataInicio,
            DataFimVigencia = dataInicio.AddDays(-1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.DataFimVigencia)
            .WithErrorMessage("Data de fim da vigência deve ser posterior à data de início");
    }

    [Fact]
    public void Should_Have_Error_When_DataFimVigencia_Equals_DataInicio()
    {
        // Arrange
        var dataInicio = DateTime.Today.AddDays(1);
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = dataInicio,
            DataFimVigencia = dataInicio
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.DataFimVigencia)
            .WithErrorMessage("Data de fim da vigência deve ser posterior à data de início");
    }

    [Fact]
    public void Should_Not_Have_Error_When_DataInicioVigencia_Is_Today()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = DateTime.Today,
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.DataInicioVigencia);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1500.50m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Not_Have_Error_When_ValorPremio_Has_Decimals()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 999.99m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(1)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.ValorPremio);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Vigencia_Period_Is_Very_Long()
    {
        // Arrange
        var request = new CriarContratacaoRequest
        {
            PropostaId = Guid.NewGuid(),
            ValorPremio = 1000m,
            DataInicioVigencia = DateTime.Today.AddDays(1),
            DataFimVigencia = DateTime.Today.AddYears(10)
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}