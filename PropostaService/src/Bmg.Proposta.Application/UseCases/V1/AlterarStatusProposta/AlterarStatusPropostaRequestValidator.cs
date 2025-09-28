using Bmg.Proposta.CrossCutting.Validator;
using Bmg.Proposta.Domain.Enums;
using FluentValidation;

namespace Bmg.Proposta.Application.UseCases.V1.AlterarStatusProposta;

public class AlterarStatusPropostaRequestValidator : CustomValidatorBase<AlterarStatusPropostaRequest>
{
    public AlterarStatusPropostaRequestValidator()
    {
        RuleFor(x => x.NovoStatus)
            .GreaterThan(0).WithMessage("Novo status é obrigatório")
            .Must(BeValidStatus).WithMessage("Status inválido. Valores aceitos: 1 (EmAnalise), 2 (Aprovada), 3 (Rejeitada)");
    }

    private static bool BeValidStatus(int status)
    {
        return Enum.IsDefined(typeof(StatusProposta), status);
    }
}