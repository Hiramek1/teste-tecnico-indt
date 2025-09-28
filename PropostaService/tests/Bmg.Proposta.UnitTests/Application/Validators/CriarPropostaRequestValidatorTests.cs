using Bmg.Proposta.Application.UseCases.V1.CriarProposta;
using FluentValidation.TestHelper;

namespace Bmg.Proposta.UnitTests.Application.Validators;

public class CriarPropostaRequestValidatorTests
{
    private readonly CriarPropostaRequestValidator _validator;

    public CriarPropostaRequestValidatorTests()
    {
        _validator = new CriarPropostaRequestValidator();
    }

    [Fact]
    public void Should_Have_Error_When_NomeSegurado_Is_Empty()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "",
            CpfSegurado = "11144477735",
            ValorSeguro = 10000m,
            TipoSeguro = 1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.NomeSegurado)
            .WithErrorMessage("Nome do segurado é obrigatório");
    }

    [Fact]
    public void Should_Have_Error_When_CpfSegurado_Is_Invalid()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "123456789",
            ValorSeguro = 10000m,
            TipoSeguro = 1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.CpfSegurado)
            .WithErrorMessage("CPF deve conter exatamente 11 dígitos");
    }

    [Fact]
    public void Should_Have_Error_When_ValorSeguro_Is_Zero_Or_Negative()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 0m,
            TipoSeguro = 1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.ValorSeguro)
            .WithErrorMessage("Valor do seguro deve ser maior que zero");
    }

    [Theory]
    [InlineData(1)] // Vida
    [InlineData(2)] // Auto
    [InlineData(3)] // Residencial
    [InlineData(4)] // Empresarial
    [InlineData(5)] // Viagem
    public void Should_Not_Have_Error_When_TipoSeguro_Is_Valid(int tipoSeguro)
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 10000m,
            TipoSeguro = tipoSeguro
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveValidationErrorFor(x => x.TipoSeguro);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(99)]
    [InlineData(-1)]
    public void Should_Have_Error_When_TipoSeguro_Is_Invalid(int tipoSeguro)
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 10000m,
            TipoSeguro = tipoSeguro
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.TipoSeguro)
            .WithErrorMessage("Tipo de seguro inválido. Valores aceitos: Vida (1), Auto (2), Residencial (3), Empresarial (4), Viagem (5)");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var request = new CriarPropostaRequest
        {
            NomeSegurado = "João Silva",
            CpfSegurado = "11144477735",
            ValorSeguro = 10000m,
            TipoSeguro = 1
        };

        // Act & Assert
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}