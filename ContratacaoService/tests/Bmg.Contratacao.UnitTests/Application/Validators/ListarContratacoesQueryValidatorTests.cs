using Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;
using FluentValidation.TestHelper;

namespace Bmg.Contratacao.UnitTests.Application.Validators;

public class ListarContratacoesQueryValidatorTests
{
    private readonly ListarContratacoesQueryValidator _validator;

    public ListarContratacoesQueryValidatorTests()
    {
        _validator = new ListarContratacoesQueryValidator();
    }

    [Theory]
    [InlineData(1)] // Ativo
    [InlineData(2)] // Cancelado
    [InlineData(3)] // Suspenso
    [InlineData(4)] // Vencido
    public void Should_Not_Have_Error_When_Status_Is_Valid(int status)
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = status,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(-1)]
    [InlineData(10)]
    public void Should_Have_Error_When_Status_Is_Invalid(int status)
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = status,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Status)
            .WithErrorMessage("Status deve ser 1 (Ativo), 2 (Cancelado), 3 (Suspenso) ou 4 (Vencido)");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Status_Is_Null()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Should_Not_Have_Error_When_PropostaId_Is_Valid()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = Guid.NewGuid()
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.PropostaId);
    }

    [Fact]
    public void Should_Not_Have_Error_When_PropostaId_Is_Empty()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = Guid.Empty
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.PropostaId);
    }

    [Fact]
    public void Should_Not_Have_Error_When_PropostaId_Is_Null()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveValidationErrorFor(x => x.PropostaId);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Query_Is_Valid_With_Both_Parameters()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = 1,
            PropostaId = Guid.NewGuid()
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Not_Have_Error_When_All_Parameters_Are_Null()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = null,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Have_Only_Status_Error_When_Status_Is_Invalid_And_PropostaId_Is_Null()
    {
        // Arrange
        var query = new ListarContratacoesQuery
        {
            Status = 10,
            PropostaId = null
        };

        // Act & Assert
        var result = _validator.TestValidate(query);
        result.ShouldHaveValidationErrorFor(x => x.Status);
        result.ShouldNotHaveValidationErrorFor(x => x.PropostaId);
    }
}