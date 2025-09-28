using Bmg.Proposta.Application.UseCases.V1.ListarPropostas;
using FluentValidation.TestHelper;

namespace Bmg.Proposta.UnitTests.Application.Validators;

public class ListarPropostasQueryValidatorTests
{
    private readonly ListarPropostasQueryValidator _validator;

    public ListarPropostasQueryValidatorTests()
    {
        _validator = new ListarPropostasQueryValidator();
    }

    [Theory]
    [InlineData(1)] // EmAnalise
    [InlineData(2)] // Aprovada
    [InlineData(3)] // Rejeitada
    public void Should_Not_Have_Error_When_Status_Is_Valid(int status)
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = status,
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-1)]
    [InlineData(10)]
    public void Should_Have_Error_When_Status_Is_Invalid(int status)
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = status,
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Status)
            .WithErrorMessage("Status deve ser 1 (EmAnalise), 2 (Aprovada) ou 3 (Rejeitada)");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Status_Is_Null()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Should_Not_Have_Error_When_CpfSegurado_Is_Empty()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = 1,
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.CpfSegurado);
    }

    [Fact]
    public void Should_Not_Have_Error_When_CpfSegurado_Is_Valid()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = 1,
            CpfSegurado = "11144477735"
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.CpfSegurado);
    }

    [Fact]
    public void Should_Have_Error_When_CpfSegurado_Has_Wrong_Length()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = 1,
            CpfSegurado = "123456789"
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.CpfSegurado)
            .WithErrorMessage("CPF deve ter exatamente 11 dígitos");
    }


    [Fact]
    public void Should_Have_Error_When_CpfSegurado_Is_Invalid()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = 1,
            CpfSegurado = "12345678901"
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.CpfSegurado)
            .WithErrorMessage("CPF inválido");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Query_Is_Valid()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = 2,
            CpfSegurado = "11144477735"
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Not_Have_Error_When_All_Fields_Are_Empty_Or_Null()
    {
        // Arrange
        var query = new ListarPropostasQuery
        {
            Status = null,
            CpfSegurado = string.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }
}