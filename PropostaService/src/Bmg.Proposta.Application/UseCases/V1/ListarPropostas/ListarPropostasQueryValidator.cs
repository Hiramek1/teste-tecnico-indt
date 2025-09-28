using Bmg.Proposta.CrossCutting.Validator;
using FluentValidation;

namespace Bmg.Proposta.Application.UseCases.V1.ListarPropostas;

public class ListarPropostasQueryValidator : CustomValidatorBase<ListarPropostasQuery>
{
    public ListarPropostasQueryValidator()
    {
        RuleFor(x => x.Status)
            .Must(status => !status.HasValue || (status >= 1 && status <= 3))
            .WithMessage("Status deve ser 1 (EmAnalise), 2 (Aprovada) ou 3 (Rejeitada)")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.CpfSegurado)
            .Must(cpf => string.IsNullOrEmpty(cpf) || cpf.Length == 11)
            .WithMessage("CPF deve ter exatamente 11 dígitos")
            .Must(cpf => string.IsNullOrEmpty(cpf) || cpf.All(char.IsDigit))
            .WithMessage("CPF deve conter apenas números")
            .Must(BeValidCpf)
            .WithMessage("CPF inválido")
            .When(x => !string.IsNullOrEmpty(x.CpfSegurado));
    }

    private static bool BeValidCpf(string? cpf)
    {
        if (string.IsNullOrEmpty(cpf) || cpf.Length != 11)
            return true;

        if (cpf.All(c => c == cpf[0]))
            return false;

        var sum = 0;
        for (int i = 0; i < 9; i++)
            sum += int.Parse(cpf[i].ToString()) * (10 - i);

        var remainder = sum % 11;
        var firstDigit = remainder < 2 ? 0 : 11 - remainder;

        if (int.Parse(cpf[9].ToString()) != firstDigit)
            return false;

        sum = 0;
        for (int i = 0; i < 10; i++)
            sum += int.Parse(cpf[i].ToString()) * (11 - i);

        remainder = sum % 11;
        var secondDigit = remainder < 2 ? 0 : 11 - remainder;

        return int.Parse(cpf[10].ToString()) == secondDigit;
    }
}