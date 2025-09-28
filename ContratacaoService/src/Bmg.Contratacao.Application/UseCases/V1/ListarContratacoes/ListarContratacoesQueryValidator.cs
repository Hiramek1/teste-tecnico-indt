using Bmg.Contratacao.CrossCutting.Validator;
using FluentValidation;

namespace Bmg.Contratacao.Application.UseCases.V1.ListarContratacoes;

public class ListarContratacoesQueryValidator : CustomValidatorBase<ListarContratacoesQuery>
{
    public ListarContratacoesQueryValidator()
    {
        RuleFor(x => x.Status)
            .Must(status => !status.HasValue || (status >= 1 && status <= 4))
            .WithMessage("Status deve ser 1 (Ativo), 2 (Cancelado), 3 (Suspenso) ou 4 (Vencido)")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.PropostaId)
            .NotEmpty()
            .WithMessage("ID da proposta é obrigatório")
            .When(x => x.PropostaId.HasValue);
    }
}