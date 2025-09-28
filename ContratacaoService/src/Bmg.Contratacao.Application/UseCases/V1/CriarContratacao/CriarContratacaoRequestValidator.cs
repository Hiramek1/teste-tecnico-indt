using Bmg.Contratacao.CrossCutting.Validator;
using FluentValidation;

namespace Bmg.Contratacao.Application.UseCases.V1.CriarContratacao;

public class CriarContratacaoRequestValidator : CustomValidatorBase<CriarContratacaoRequest>
{
    public CriarContratacaoRequestValidator()
    {
        RuleFor(x => x.PropostaId)
            .NotEmpty().WithMessage("ID da proposta é obrigatório");

        RuleFor(x => x.ValorPremio)
            .GreaterThan(0).WithMessage("Valor do prêmio deve ser maior que zero");

        RuleFor(x => x.DataInicioVigencia)
            .NotEmpty().WithMessage("Data de início da vigência é obrigatória")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Data de início da vigência não pode ser anterior à data atual");

        RuleFor(x => x.DataFimVigencia)
            .NotEmpty().WithMessage("Data de fim da vigência é obrigatória")
            .GreaterThan(x => x.DataInicioVigencia).WithMessage("Data de fim da vigência deve ser posterior à data de início");
    }
}