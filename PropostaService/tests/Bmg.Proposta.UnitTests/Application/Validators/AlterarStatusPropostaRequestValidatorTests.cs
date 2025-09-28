using Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;
using FluentValidation.TestHelper;

namespace Bmg.Proposta.UnitTests.Application.Validators;

public class AlterarStatusPropostaRequestValidatorTests
{
    private readonly AlterarStatusPropostaRequestValidator _validator;

    public AlterarStatusPropostaRequestValidatorTests()
    {
        _validator = new AlterarStatusPropostaRequestValidator();
    }

    [Fact]
    public void Should_Have_Error_When_NovoStatus_Is_Zero()
    {
        // Arrange
        var request = new AlterarStatusPropostaRequest
        {
            NovoStatus = 0
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.NovoStatus)
            .WithErrorMessage("Novo status é obrigatório");
    }

    [Fact]
    public void Should_Have_Error_When_NovoStatus_Is_Negative()
    {
        // Arrange
        var request = new AlterarStatusPropostaRequest
        {
            NovoStatus = -1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.NovoStatus)
            .WithErrorMessage("Novo status é obrigatório");
    }

    [Theory]
    [InlineData(1)] // EmAnalise
    [InlineData(2)] // Aprovada
    [InlineData(3)] // Rejeitada
    public void Should_Not_Have_Error_When_NovoStatus_Is_Valid(int novoStatus)
    {
        // Arrange
        var request = new AlterarStatusPropostaRequest
        {
            NovoStatus = novoStatus
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.NovoStatus);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(10)]
    [InlineData(99)]
    public void Should_Have_Error_When_NovoStatus_Is_Invalid(int novoStatus)
    {
        // Arrange
        var request = new AlterarStatusPropostaRequest
        {
            NovoStatus = novoStatus
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.NovoStatus)
            .WithErrorMessage("Status inválido. Valores aceitos: 1 (EmAnalise), 2 (Aprovada), 3 (Rejeitada)");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var request = new AlterarStatusPropostaRequest
        {
            NovoStatus = 2 // Aprovada
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}