using Bmg.Proposta.CrossCutting.Validator;
using FluentValidation;

namespace Bmg.Proposta.Application.UseCases.V1.CriarProposta;

public class CriarPropostaRequestValidator : CustomValidatorBase<CriarPropostaRequest>
{
    public CriarPropostaRequestValidator()
    {
        RuleFor(x => x.NomeSegurado)
            .NotNullOrEmpty("Nome do segurado é obrigatório")
            .MaximumLength(255).WithMessage("Nome do segurado não pode exceder 255 caracteres");

        RuleFor(x => x.CpfSegurado)
            .NotNullOrEmpty("CPF do segurado é obrigatório")
            .Matches(@"^\d{11}$").WithMessage("CPF deve conter exatamente 11 dígitos")
            .Must(BeValidCpf).WithMessage("CPF inválido");

        RuleFor(x => x.ValorSeguro)
            .GreaterThan(0).WithMessage("Valor do seguro deve ser maior que zero");

        RuleFor(x => x.TipoSeguro)
            .NotNullOrEmpty("Tipo de seguro é obrigatório")
            .Must(BeValidTipoSeguro).WithMessage("Tipo de seguro inválido. Valores aceitos: Vida, Residencial, Automotivo");
    }

    private static bool BeValidCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        var cpfLimpo = cpf.Replace(".", "").Replace("-", "").Trim();

        if (cpfLimpo.Length != 11)
            return false;

        if (!cpfLimpo.All(char.IsDigit))
            return false;

        if (cpfLimpo.All(c => c == cpfLimpo[0]))
            return false;

        var soma = 0;
        for (var i = 0; i < 9; i++)
            soma += int.Parse(cpfLimpo[i].ToString()) * (10 - i);

        var resto = soma % 11;
        var primeiroDigito = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpfLimpo[9].ToString()) != primeiroDigito)
            return false;

        soma = 0;
        for (var i = 0; i < 10; i++)
            soma += int.Parse(cpfLimpo[i].ToString()) * (11 - i);

        resto = soma % 11;
        var segundoDigito = resto < 2 ? 0 : 11 - resto;

        return int.Parse(cpfLimpo[10].ToString()) == segundoDigito;
    }

    private static bool BeValidTipoSeguro(string tipoSeguro)
    {
        var tiposValidos = new[] { "Vida", "Residencial", "Automotivo" };
        return tiposValidos.Contains(tipoSeguro, StringComparer.OrdinalIgnoreCase);
    }
}